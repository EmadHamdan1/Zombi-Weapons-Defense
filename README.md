# Zombi Weapons Defense

لعبة دمج أسلحة ودفاع ضد الزومبي (2D عمودية). Unity **6000.3.26f1 LTS** مع URP 2D.

## البنية

| المجلد | الوظيفة |
|---|---|
| `Assets/_Game/Core` | منطق C# خالص بلا `UnityEngine`: ‏EventBus وآلة الحالات وحلقة اللعب |
| `Assets/_Game/App` | نقطة التركيب (VContainer) وربط المنطق بـ Unity |
| `Assets/_Game/Editor` | أدوات المحرر (قائمة `ZWD`) |
| `Assets/_Game/Tests` | اختبارات EditMode |
| `ci/CoreTests` | تشغيل اختبارات `Core` على GitHub Actions بدون Unity |

## حلقة اللعب

`Preparation → Combat → CardSelection → Preparation`، وعند الخسارة `Combat → Result` ثم إعادة (`Preparation`) أو إحياء (`Combat`).

## قواعد الكود

- كل نظام يتواصل عبر `IEventBus` أو واجهات، ويُسجَّل في `GameLifetimeScope`.
- `Domain Reload` معطّل في المشروع: لا تحتفظ بحالة قابلة للتغيير في متغيرات `static`.
- كل ملف أو مجلد داخل `Assets` يُرفع مع ملف `.meta` الخاص به.
- كل مرحلة في فرع `feature/...` مستقل، وتُدمج في `main` بعد اختبارها في Unity.

## المراحل

- [ ] 0: الأساس (بانتظار الاختبار في Unity)
- [ ] 1: رقعة الدمج
- [ ] 2: القتال
- [ ] 3: الموجات وأنواع الزومبي
- [ ] 4: بطاقات التطوير
- [ ] 5: الاقتصاد والتقدم الدائم
- [ ] 6: الإعلانات
- [ ] 7: الواجهة والتأثيرات والصوت
- [ ] 8: التحليلات والتوازن
- [ ] 9: الإطلاق التجريبي
