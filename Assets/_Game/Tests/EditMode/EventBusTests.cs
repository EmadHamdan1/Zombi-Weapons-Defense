using System;
using System.Collections.Generic;
using NUnit.Framework;
using ZWD.Core.Events;

namespace ZWD.Tests
{
    public sealed class EventBusTests
    {
        private struct Ping
        {
            public int Value;
        }

        private List<Exception> _errors;
        private EventBus _bus;

        [SetUp]
        public void SetUp()
        {
            _errors = new List<Exception>();
            _bus = new EventBus(_errors.Add);
        }

        [Test]
        public void Publish_DeliversToSubscriber()
        {
            var received = 0;
            _bus.Subscribe<Ping>(ping => received = ping.Value);

            _bus.Publish(new Ping { Value = 7 });

            Assert.AreEqual(7, received);
        }

        [Test]
        public void Dispose_Unsubscribes_AndIsSafeToRepeat()
        {
            var calls = 0;
            var token = _bus.Subscribe<Ping>(_ => calls++);

            token.Dispose();
            token.Dispose();
            _bus.Publish(new Ping());

            Assert.AreEqual(0, calls);
        }

        [Test]
        public void UnsubscribeDuringPublish_DoesNotSkipOtherHandlers()
        {
            var secondCalls = 0;
            IDisposable first = null;
            first = _bus.Subscribe<Ping>(_ => first.Dispose());
            _bus.Subscribe<Ping>(_ => secondCalls++);

            _bus.Publish(new Ping());

            Assert.AreEqual(1, secondCalls);
        }

        [Test]
        public void FailingHandler_IsReported_AndOthersStillRun()
        {
            var calls = 0;
            _bus.Subscribe<Ping>(_ => throw new InvalidOperationException("boom"));
            _bus.Subscribe<Ping>(_ => calls++);

            _bus.Publish(new Ping());

            Assert.AreEqual(1, calls);
            Assert.AreEqual(1, _errors.Count);
        }
    }
}
