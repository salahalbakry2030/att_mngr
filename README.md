# ATT Manager (ZKTeco ADMS/PUSH)

مشروع أولي باستخدام **ASP.NET Core (.NET 8)** + **EF Core + SQL Server** لإدارة أجهزة البصمة ZKTeco عبر ADMS/PUSH، مع لوحة ويب إدارية لعرض الأجهزة والمستخدمين وإرسال بيانات المستخدم (USERINFO + Biometric Templates) إلى جهاز محدد.

## المكونات

- `AttMngr.Web`:
  - Web API endpoints لأجهزة ADMS
  - MVC Admin UI
  - EF Core data layer
  - Services لعمليات parsing/queue/ingestion

## المتطلبات

- .NET SDK 8
- SQL Server (أو LocalDB للتجربة المحلية)

## التشغيل المحلي

1. تعديل الاتصال بقاعدة البيانات في:
   - `/tmp/workspace/salahalbakry2030/att_mngr/AttMngr.Web/appsettings.json`
2. تشغيل المشروع:

```bash
cd /tmp/workspace/salahalbakry2030/att_mngr/AttMngr.Web
dotnet restore
dotnet run
```

> عند التشغيل الأول يتم تنفيذ `EnsureCreated()` وإنشاء الجداول تلقائيًا مع بيانات Demo بسيطة.

## مسارات ADMS المطلوبة للأجهزة

- `GET /iclock/getrequest?SN={serial}`
  - تحديث حالة الجهاز وآخر ظهور
  - إرجاع الأمر التالي من الطابور (أو `OK` إذا لا يوجد)
- `POST /iclock/cdata?SN={serial}`
  - استقبال بيانات الجهاز (مثل USERINFO / BIODATA / FINGERTMP / options)
  - حفظها في SQL Server

## API إضافي لنقل مستخدم إلى جهاز

- `POST /api/devices/{deviceId}/transfer-user`

Body:

```json
{
  "userId": 1
}
```

يقوم هذا بإضافة أوامر النقل إلى `DeviceCommands` ليتم سحبها من الجهاز عند `getrequest`.

## لوحة الإدارة (MVC)

- `/Devices`
  - عرض كل الأجهزة وحالتها (online/offline) وآخر ظهور
- `/Users`
  - عرض المستخدمين وعدد القوالب الحيوية لكل مستخدم
- `/Devices/Details/{id}`
  - تفاصيل الجهاز + options + آخر الأوامر
  - نموذج لاختيار مستخدم وإضافة أمر النقل للجهاز

## تصميم قاعدة البيانات (الأساسي)

- `Devices`
- `DeviceHeartbeats`
- `DeviceOptions`
- `Users`
- `BiometricTemplates`
- `DeviceCommands`
- `CommandLogs`

## ملاحظات مهمة حول ADMS/BIO

تنسيقات ADMS تختلف بين موديلات وأصدارات ZKTeco، لذلك:

- تم بناء parsing بشكل قابل للتوسعة عبر line parsers منفصلة (`IAdmsLineParser`).
- يدعم التصميم النوعين:
  - `BIODATA`
  - `FINGERTMP` (fallback)
- تم تصميم `BiometricTemplates` ليستوعب Finger/Face/Palm.
- قد تحتاج بعض الأجهزة تنسيق أوامر مختلف قليلًا (خصوصًا بناء نص أوامر النقل)، ويمكن توسيع `AdmsCommandBuilder` بسهولة حسب موديل الجهاز.

## القيود الحالية

- المشروع نسخة أولية عملية end-to-end.
- بعض تفاصيل البروتوكول تختلف بين الأجهزة (حقول إضافية أو ترتيب أعمدة مختلف).
- في الإنتاج يفضّل إضافة authentication/authorization، وإدارة retries للأوامر، وhealth checks.
