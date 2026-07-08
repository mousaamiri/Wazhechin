<div dir="rtl">
<h1 align="center">📚 واژه‌چین — Wazhechin</h1>
<p align="center">
  سیستم مدیریت امانت کتاب‌خانه با معماری MVVM حرفه‌ای
</p>

---

**واژه‌چین** به افرادی که مسئول مدیریت امانت دادن کتاب کمک می‌کند تا به‌سادگی بدانند هر کتابی را در اختیار چه کسی است و چه زمانی باید بازگردانده شود؛ بدون نیاز به ثبت‌های کاغذی پراکنده یا نگرانی از گم شدن سوابق.

کاربران می‌توانند اطلاعات مربوط به امانت و بازگشت کتب را از طریق فرم‌هایی ثبت کنند که خطاهای احتمالی را همان لحظه تشخیص می‌دهند و حتی اگر فرایند به هر دلیلی متوقف شود، اطلاعاتی که تاکنون وارد شده از بین نمی‌رود.

تمام تغییرات در سیستم ثبت و قابل پیگیری هستند؛ بنابراین اگر اشتباهی رخ دهد، می‌توان آن را به‌راحتی پیدا و اصلاح کرد. همچنین این برنامه به‌طور کامل تحت پوشش تست‌های خودکار قرار دارد که احتمال بروز باگ‌های پنهان را تا حد زیادی کاهش می‌دهد.


---

## ⬇️ دانلود و اجرا (نسخه آماده)

آخرین نسخهٔ پایدار برنامه به‌صورت آمادهٔ اجرا منتشر شده است — نیازی به نصب Visual Studio یا build کردن پروژه نیست.

<p align="center">
  <a href="https://github.com/mousaamiri/Wazhechin/releases/download/v1.0.0/Wazhechin-1.0.0.zip">
    <img src="https://img.shields.io/badge/⬇️_دانلود_Wazhechin_v1.0.0-(~28MB)-success?style=for-the-badge" />
  </a>
  <br/>
  <sub>یا از <a href="https://github.com/mousaamiri/Wazhechin/releases/latest">صفحهٔ Releases</a> جدیدترین نسخه را دریافت کنید.</sub>
</p>

**مراحل اجرا:**

1. فایل `Wazhechin-1.0.0.zip` را دانلود و **Extract** کنید.
2. فایل اجرایی `Wazhechin.Desktop.exe` را اجرا کنید.
3. در اولین اجرا، برنامه به‌صورت خودکار یک کاربر ادمین پیش‌فرض در دیتابیس می‌سازد.

> **پیش‌نیاز:** [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) و یک نمونهٔ SQL Server (نسخهٔ LocalDB هم کافی است). در صورت نیاز، `ConnectionString` را در فایل `appsettings.json` مطابق [راهنمای نصب](#-راهنمای-نصب-و-اجرا) تنظیم کنید.

---

<!-- 👇 از اینجا به بعد بخش‌های فنی قبلیِ خودت (نصب، معماری، تکنولوژی‌ها) رو بچسبون -->
<p align="center">
  <a href="https://github.com/mousaamiri/Wazhechin/releases/latest">
    <img src="https://img.shields.io/github/v/release/mousaamiri/Wazhechin?style=for-the-badge&color=success&label=Release" />
  </a>
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet" />
  <img src="https://img.shields.io/badge/WPF-Windows-0078D4?style=for-the-badge&logo=windows" />
  <img src="https://img.shields.io/badge/EF_Core-10.0-68217A?style=for-the-badge" />
  <img src="https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white" />
  <img src="https://img.shields.io/badge/MahApps.Metro-UI-blue?style=for-the-badge" />
  <img src="https://img.shields.io/badge/CommunityToolkit.Mvvm-✓-green?style=for-the-badge" />
</p>

---

## 📖 درباره پروژه

**واژه‌چین** یک اپلیکیشن دسکتاپ ویندوزی برای مدیریت امانت کتاب‌خانه است که با هدف نمایش یک پیاده‌سازی حرفه‌ای از معماری **MVVM** در محیط WPF توسعه داده شده است.

این پروژه شامل:
- مدیریت کامل **کتاب‌ها، نویسندگان، دسته‌بندی‌ها**
- مدیریت **اعضا و آدرس‌های آن‌ها**
- سیستم **امانت و استرداد کتاب**
- **داشبورد** آماری
- سیستم **احراز هویت** کاربران با Auto-seeding ادمین اولیه
- **تغییر تم و رنگ** برنامه در زمان اجرا (MahApps.Metro ThemeManager)

---

## 📸 نمایی از برنامه

### 🎬 دموی ویدیویی

نمایش کامل امکانات برنامه را در ویدیوی دمو مشاهده کنید:

<p align="center">
  <a href="docs/videos/demo.mp4">▶️ مشاهده ویدیوی دمو (demo.mp4)</a>
</p>

### 🖼️ اسکرین‌شات‌ها

<table align="center">
  <tr>
    <td align="center" width="50%">
      <img src="docs/images/login.png" width="100%" /><br/>
      <sub><b>صفحه ورود</b></sub>
    </td>
    <td align="center" width="50%">
      <img src="docs/images/login-2.png" width="100%" /><br/>
      <sub><b>احراز هویت</b></sub>
    </td>
  </tr>
  <tr>
    <td align="center" width="50%">
      <img src="docs/images/dahsboard.png" width="100%" /><br/>
      <sub><b>داشبورد آماری</b></sub>
    </td>
    <td align="center" width="50%">
      <img src="docs/images/list.png" width="100%" /><br/>
      <sub><b>لیست و جستجو</b></sub>
    </td>
  </tr>
  <tr>
    <td align="center" width="50%">
      <img src="docs/images/details.png" width="100%" /><br/>
      <sub><b>فرم جزئیات و ویرایش</b></sub>
    </td>
    <td align="center" width="50%">
      <img src="docs/images/message.png" width="100%" /><br/>
      <sub><b>پیام‌های تأیید / هشدار / خطا</b></sub>
    </td>
  </tr>
  <tr>
    <td align="center" width="50%">
      <img src="docs/images/change-theme.png" width="100%" /><br/>
      <sub><b>تغییر تم (Light / Dark)</b></sub>
    </td>
    <td align="center" width="50%">
      <img src="docs/images/cahnge-accent.png" width="100%" /><br/>
      <sub><b>تغییر رنگ Accent</b></sub>
    </td>
  </tr>
  <tr>
    <td align="center" colspan="2">
      <img src="docs/images/custome-settings.png" width="50%" /><br/>
      <sub><b>تنظیمات سفارشی</b></sub>
    </td>
  </tr>
</table>

---

## 🏗️ معماری پروژه

پروژه از معماری **Layered Architecture** با الگوی **MVVM** پیروی می‌کند و به ۸ پروژه مجزا تقسیم شده است:

```
Solution 'Wazhechin'
│
├── Wazhechin.Desktop          ← لایه UI / WPF
├── Wazhechin.ViewModel        ← لایه ViewModel (قلب پروژه)
├── Wazhechin.Service          ← لایه Business Logic
├── Wazhechin.Data             ← لایه Data Access / Repository
├── Wazhechin.Model            ← موجودیت‌ها و DTO ها
├── Wazhechin.Common           ← کلاس‌های مشترک (Result Pattern)
├── Wazhechin.Infra.DependencyInjection  ← تنظیمات DI
└── Wazhechin.ViewModelTest    ← تست‌های واحد ViewModel
```

### جریان داده

```
View (XAML)  ←→  ViewModel  ←→  Service  ←→  Repository  ←→  DbContext (SQL Server)
```

### اتصال View به ViewModel

در این پروژه هیچ code-behind ای برای mapping استفاده نشده. اتصال View به ViewModel کاملاً از طریق **DataTemplate** در `App.xaml` انجام می‌شود:

```xml
<DataTemplate DataType="{x:Type bookVm:BookListViewModel}">
    <book:BooksList />
</DataTemplate>
<DataTemplate DataType="{x:Type bookVm:BookDetailViewModel}">
    <book:DetailBook />
</DataTemplate>
<!-- و به همین شکل برای تمام موجودیت‌ها -->
```

این رویکرد تضمین می‌کند که لایه View هیچ وابستگی مستقیمی به ViewModel ندارد.

---

## ⭐ بخش ViewModel — پیچیده‌ترین و مهم‌ترین لایه

این لایه مغز اصلی پروژه است و چندین ساب‌سیستم پیشرفته را در خود جای داده:

### 🔷 سیستم Wrapper و Change Tracking

پیچیده‌ترین و چالش‌برانگیزترین بخش پروژه، سیستم **Wrapper** است که تغییرات مدل را در لحظه ردیابی می‌کند.

```
Observable                        ← پایه INotifyPropertyChanged
    └── NotifyDataErrorInfoBase   ← مدیریت خطاهای اعتبارسنجی (INotifyDataErrorInfo)
            └── ModelWrapper<T>   ← هسته اصلی: Change Tracking + Validation
                    ├── AuthorWrapper
                    ├── BookWrapper
                    ├── MemberWrapper
                    ├── LoanWrapper
                    ├── UserWrapper
                    └── BookCategoryWrapper
```

**قابلیت‌های کلیدی `ModelWrapper<T>`:**

| قابلیت | توضیح |
|--------|-------|
| `IsChanged` | تشخیص تغییر هر property به صورت لحظه‌ای |
| `IsValid` | اعتبارسنجی کامل مدل و تمام tracked objects |
| `AcceptChanges()` | تأیید تغییرات و پاک‌سازی تاریخچه |
| `RejectChanges()` | بازگشت به مقادیر اولیه از طریق Reflection |
| `GetOriginalValue<T>()` | دسترسی به مقدار اولیه هر فیلد |
| `GetIsChanged(prop)` | بررسی تغییر یک property خاص |
| `RegisterComplexProperties` | ثبت property های تو در تو برای ردیابی |
| `RegisterCollectionProperties` | ثبت کالکشن‌ها و sync خودکار با مدل |

**نمونه کد — UserWrapper:**

```csharp
[Required(ErrorMessage = "نام کاربری نمی‌تواند خالی باشد.")]
[MaxLength(50, ErrorMessage = "نام کاربری نمی‌تواند بیش از {1} کاراکتر باشد.")]
[RegularExpression(@"^[a-zA-Z0-9]+$", ErrorMessage = "نام کاربری فقط می‌تواند شامل حروف و اعداد باشد.")]
public string UserName
{
    get => GetValue<string>();
    set => SetValue(value);
}

// تمام این موارد به صورت خودکار توسط ModelWrapper مدیریت می‌شود:
public bool UserNameIsChanged => GetIsChanged(nameof(UserName));
public string UserNameOriginalValue => GetOriginalValue<string>(nameof(UserName));
```

### ⚠️ چالش شناخته‌شده: Circular Reference در Wrapper

یکی از چالش‌های واقعی این پروژه، موقعیتی است که مدل‌های تو در تو به یکدیگر ارجاع دوری (Circular Reference) دارند.

**مثال از پروژه:** موجودیت `Member` یک `MemberAddress` دارد. اگر `MemberAddress` خودش یک navigation property به `Member` داشته باشد (که EF Core با Lazy Loading آن را populate می‌کند)، سیستم Wrapper وارد یک حلقه بی‌نهایت می‌شود:

```
MemberWrapper
  └── RegisterComplexProperties → MemberAddressWrapper
          └── RegisterComplexProperties → MemberWrapper  ← 💥 crash
```

**راه‌حل‌های بررسی‌شده:**
- جلوگیری از Lazy Loading برای navigation property های دوری
- استفاده از `[JsonIgnore]` یا `[IgnoreDataMember]` روی property های چرخشی
- Override کردن `InitializeComplexProperties` در Wrapper مربوطه و نادیده گرفتن property چرخشی

> این چالش در نسخه‌های بعدی برطرف خواهد شد.

### 🔷 سیستم `ChangeTrackingCollection<T>`

کالکشنی که تغییرات آیتم‌ها (افزوده‌شده، حذف‌شده، تغییریافته) را جداگانه ردیابی می‌کند:

```csharp
public ReadOnlyObservableCollection<T> AddedItems { get; }
public ReadOnlyObservableCollection<T> RemovedItems { get; }
public ReadOnlyObservableCollection<T> ModifiedItems { get; }
public bool IsChanged => _addedItems.Count > 0 || _removedItems.Count > 0 || _modifiedItems.Count > 0;
public bool IsValid => this.All(x => x.IsValid);
```

این کلاس از `ObservableCollection<T>` ارث می‌برد و `IValidatableTrackingObject` را پیاده‌سازی می‌کند. هنگام `RejectChanges` آیتم‌های حذف‌شده بازگردانده و آیتم‌های اضافه‌شده حذف می‌شوند.

### 🔷 ساختار ViewModel ها

هر موجودیت دارای یک **DetailViewModel** (فرم ویرایش) و یک **ListViewModel** (لیست و جستجو) است:

```
ViewModels/
├── Account/      → AuthenticationViewModel
├── AuthorVm/     → AuthorDetailViewModel, AuthorListViewModel
├── BookVm/       → BookDetailViewModel, BookListViewModel
├── CategoryVm/   → BookCategoryDetailViewModel, BookCategoryListViewModel
├── MemberVm/     → MemberDetailViewModel, MemberListViewModel
├── DashboardVm/  → DashboardViewModel
└── NavigationVm/ → NavigationViewModel, NavigationItem
```

### 🔷 سیستم Event Aggregator

ارتباط بین ViewModel ها از طریق دو Event مجزا مدیریت می‌شود:

```csharp
DetailViewModelChangedEvent   // اطلاع‌رسانی تغییر در فرم جزئیات
NavigationItemChangedEvent    // تغییر آیتم انتخابی در منوی ناوبری
```

### 🔷 الگوی Factory برای ViewModel

```csharp
// ساخت dynamic و type-safe ویو مدل‌ها با DI
IDetailViewModelFactory → ViewModelFactory → ListViewModelFactory
```

---

## 🎨 لایه Desktop — طراحی UI با MahApps.Metro

لایه فرانت‌اند پروژه با فریم‌ورک **[MahApps.Metro](https://mahapps.com/)** طراحی شده که یک UI مدرن Material Design-like برای WPF فراهم می‌کند.

### راه‌اندازی اپلیکیشن با Generic Host

یکی از نقاط قوت معماری این پروژه، استفاده از **Microsoft.Extensions.Hosting** برای مدیریت چرخه حیات برنامه است:

```csharp
protected override async void OnStartup(StartupEventArgs e)
{
    var builder = new HostApplicationBuilder(e.Args);
    builder.Configuration.AddJsonFile("appsettings.json");

    builder.Services.DefaultDependencyConfig(builder.Configuration);   // Data Layer
    builder.Services.AddViewModelLayerServices();                       // ViewModel Layer
    builder.Services.AddSingleton<MainWindow>();
    builder.Services.AddSingleton<AuthenticationWindow>();
    builder.Services.AddTransient<IDialogCoordinator, DialogCoordinator>();
    builder.Services.AddTransient<IAppDialogService, AppDialogService>();
    builder.Services.AddTransient<IWindowDialogService, WindowDialogService>();
    builder.Services.AddTransient<IMessageService, MessageService>();

    _host = builder.Build();
    await Initialize(_host);  // ← اطمینان از وجود ادمین اولیه
    
    var mainWindow = _host.Services.GetRequiredService<AuthenticationWindow>();
    mainWindow.Show();
}
```

برنامه قبل از نمایش هر پنجره‌ای، از طریق `IAuthService.EnsureAdminUserAsync()` اطمینان حاصل می‌کند که حداقل یک کاربر ادمین در دیتابیس وجود دارد.

### تغییر تم در زمان اجرا

`MainWindowViewModel` از **CommunityToolkit.Mvvm** و **MahApps ThemeManager** استفاده می‌کند تا کاربر بتواند رنگ و تم برنامه را در زمان اجرا تغییر دهد:

```csharp
// تغییر رنگ accent
ThemeManager.Current.ChangeThemeColorScheme(Application.Current, name);

// تغییر تم (Light/Dark)
ThemeManager.Current.ChangeThemeBaseColor(Application.Current, name);
```

### ساختار لایه Desktop

```
Wazhechin.Desktop/
├── Views/              ← فایل‌های XAML
│   ├── Account/        ← صفحه ورود
│   ├── Author/         ← لیست و جزئیات نویسنده
│   ├── Book/           ← لیست و جزئیات کتاب
│   ├── BookCategory/   ← لیست و جزئیات دسته‌بندی
│   ├── Member/         ← لیست و جزئیات عضو
│   ├── Dash/           ← داشبورد
│   ├── BaseView/       ← Base View های مشترک (DataGrid, List)
│   ├── Dialogs/        ← Error, Info, Warning Dialog
│   └── Options/        ← MainWindow, NavigationView
├── Vm/
│   └── MainWindowViewModel.cs  ← مدیریت تم و navigation اصلی
├── Services/
│   ├── AppDialogService.cs       ← مدیریت دیالوگ‌های MahApps
│   ├── ApplicationHostService.cs ← چرخه حیات اپ
│   ├── MessageService.cs         ← نمایش پیام‌های تأیید/هشدار/خطا
│   └── WindowDialogService.cs    ← مدیریت پنجره‌های مودال
├── Behaviors/          ← Attached Behaviors (Button, TextBox, Change)
├── Controls/           ← Custom Controls (ChangeTrackingCollectionInfo, InfoCard)
├── Converter/          ← Value Converters (12 عدد)
├── DesignData/         ← داده‌های Design Time برای XAML Designer
├── Resources/Assets/   ← آیکون‌ها و تصاویر
└── Themes/Styles/      ← Style های سفارشی (15 فایل ResourceDictionary)
```

### Value Converter های سفارشی

| Converter | کاربرد |
|-----------|---------|
| `BooksListToStringConverter` | تبدیل لیست کتاب‌ها به رشته |
| `AuthorListToStringConverter` | تبدیل لیست نویسندگان به رشته |
| `OriginalValueConverter` | نمایش مقدار اصلی در کنار مقدار فعلی |
| `ComboBoxOriginalValueConverter` | نمایش مقدار اصلی ComboBox |
| `EnumToFontAwesomeMahAppIconConverter` | تبدیل enum به آیکون FontAwesome |
| `IntToVisibilityConverter` | تبدیل عدد به Visibility |
| `BooleanNegationConverter` | نقیض Boolean |
| `BooleanToVisibilityConverter` | تبدیل Boolean به Visibility |
| `PropertyDisplayNameConverter` | نمایش DisplayName از Attribute |

---

## 🛠️ تکنولوژی‌ها و پکیج‌ها

| تکنولوژی | کاربرد |
|----------|---------|
| .NET 10 / WPF | فریم‌ورک اصلی — `net10.0-windows7.0` |
| Entity Framework Core 10 | ORM با DbContextFactory |
| SQL Server | دیتابیس اصلی |
| MahApps.Metro | UI Framework — تم، دیالوگ، کنترل‌های مدرن |
| CommunityToolkit.Mvvm | `ObservableObject`، `[ObservableProperty]` |
| Microsoft.Extensions.Hosting | Generic Host برای DI و Lifecycle |
| Microsoft.Extensions.Configuration | خواندن `appsettings.json` |
| IDialogCoordinator (MahApps) | دیالوگ‌های درون‌پنجره‌ای |

---

## 🗄️ لایه Data — Repository و UnitOfWork

تمام عملیات دیتابیس از طریق الگوی **Repository + UnitOfWork** انجام می‌شود. DI برای Repository ها مستقیم تعریف نمی‌شود و همه چیز از طریق `IUnitOfWork` در دسترس است:

```csharp
// Wazhechin.Infra.DependencyInjection
services.AddDbContextFactory<WazhechinDbContext>(options =>
    options.UseSqlServer(connectionString)
           .EnableSensitiveDataLogging()
           .EnableDetailedErrors());

services.AddTransient<IUnitOfWork, UnitOfWork>();
```

**Repository های موجود:** `AuthorRepository`، `BookRepository`، `BookAuthorRepository`، `BookCategoryRepository`، `LoanRepository`، `MemberRepository`، `UserRepository`، `DashboardRepository`

---

## 🔗 الگوی Result

در لایه `Wazhechin.Common` یک **Result Pattern** ساده و خوانا پیاده‌سازی شده:

```csharp
Result result = Result.Success("عملیات موفق بود.");
Result result = Result.Failure("خطا در ذخیره‌سازی.");

Result<Member> result = Result<Member>.Success(member);
Result<Member> result = Result<Member>.Failure("عضو یافت نشد.");

// استفاده در Service Layer:
if (!result.IsSuccess)
    return Result.Failure(result.Message);
```

---

## 🧪 لایه تست — ViewModelTest

تست‌های پروژه با تمرکز بر لایه ViewModel و به‌خصوص سیستم Wrapper نوشته شده‌اند:

```
Wazhechin.ViewModelTest/
├── BaseTest/
│   ├── DetailViewModelBaseTest.cs
│   ├── ListViewModelBaseTest.cs
│   └── SearchableCollectionBaseTests.cs
├── Wrapper/
│   ├── BasicTests.cs
│   ├── ChangeTrackingSimplePropertyTests.cs
│   ├── ChangeTrackingComplexPropertyTests.cs
│   ├── ChangeTrackingCollectionTests.cs
│   ├── ChangeNotificationSimplePropertyTests.cs
│   ├── ChangeNotificationComplexPropertyTests.cs
│   ├── ChangeNotificationCollectionPropertyTests.cs
│   ├── ValidationSimpleProperty.cs
│   ├── ValidationComplexPropertyTests.cs
│   └── ValidationClassLevelTests.cs
└── ViewModels/           ← تست‌های هر ViewModel
```

`BaseInitTests` یک پایه مشترک برای تمام تست‌ها فراهم می‌کند که موجودیت‌های `Member`، `Book` و `Loan` را با داده‌های واقعی initialize می‌کند.

---

## 🚀 راهنمای نصب و اجرا

### پیش‌نیازها

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server (هر نسخه‌ای — LocalDB هم کافی است)
- Visual Studio 2022 (نسخه 17.x به بالا) یا JetBrains Rider

### مراحل راه‌اندازی

**۱. کلون کردن مخزن**

```bash
git clone https://github.com/your-username/Wazhechin.git
cd Wazhechin
```

**۲. تنظیم Connection String**

فایل `appsettings.json` را در پروژه `Wazhechin.Desktop` باز کنید:

```json
{
  "ConnectionStrings": {
    "WazhechinDbContext": "Data Source=.; Initial Catalog=Wazhechin_DB; Integrated Security=true; MultipleActiveResultSets=true; TrustServerCertificate=true;"
  }
}
```

در صورت نیاز `Data Source` را با نام SQL Server instance خود جایگزین کنید.

**۳. اجرای Migration**

```bash
cd Wazhechin.Data
dotnet ef database update
```

**۴. اجرای پروژه**

پروژه `Wazhechin.Desktop` را به عنوان Startup Project انتخاب کرده و اجرا کنید.

> **نکته:** در اولین اجرا، برنامه به صورت خودکار یک کاربر ادمین پیش‌فرض در دیتابیس ایجاد می‌کند.

---

## 🗺️ نقشه راه

- [ ] **بهبود داشبورد** — افزودن نمودارهای آماری و گزارش‌های بصری
- [ ] **رفع چالش Circular Reference** در سیستم Wrapper برای مدل‌های با ارجاع دوری
- [ ] افزودن قابلیت Export گزارش (PDF/Excel)
- [ ] پشتیبانی از چند کاربر با سطوح دسترسی متفاوت

---

## 📁 ساختار کامل Solution

```
Solution 'Wazhechin' (8 projects)
│
├── 📦 Wazhechin.Common
│   └── Result / Result<T>
│
├── 📦 Wazhechin.Model
│   ├── Entities: Author, Book, BookAuthor, BookCategory, Loan, Member, MemberAddress, User
│   ├── Base: BaseEntity
│   └── Dto: AuthorDto, BookDto, MemberDto, DashboardDto, LookupItem, ...
│
├── 📦 Wazhechin.Data
│   ├── DbContext + SeedData
│   ├── Repositories (Interface + Implementation × 9)
│   └── UnitOfWork
│
├── 📦 Wazhechin.Service
│   ├── AuthorService, BookService, MemberService, DashboardService
│   ├── AuthService (احراز هویت + EnsureAdminUser)
│   └── Base: IServiceBase
│
├── 📦 Wazhechin.ViewModel  ⭐
│   ├── Base: Observable, DetailViewModelBase, ListViewModelBase, ISearchableCollection
│   ├── Wrapper: ModelWrapper<T>, ChangeTrackingCollection<T>, NotifyDataErrorInfoBase
│   ├── Interfaces: IMainViewModel, IDetailViewModel, IListViewModel, ...
│   ├── ViewModels: (Author, Book, Category, Member, Dashboard, Navigation, Account)
│   ├── Helper: ViewModelFactory, ListViewModelFactory, IDetailViewModelFactory
│   └── DI: DependencyConfigForViewModelLayer
│
├── 📦 Wazhechin.Infra.DependencyInjection
│   └── DependencyConfig (Extension Method برای IServiceCollection)
│
├── 📦 Wazhechin.Desktop  ⭐
│   ├── App.xaml — DataTemplate mapping + MahApps resources
│   ├── App.xaml.cs — Generic Host setup
│   ├── Views, Controls, Behaviors, Converters (12 عدد)
│   ├── Services: Dialog, Message, Window, ApplicationHost
│   ├── Themes: 15 فایل ResourceDictionary سفارشی
│   └── Vm/MainWindowViewModel.cs — مدیریت تم
│
└── 📦 Wazhechin.ViewModelTest
    ├── Wrapper Tests (11 فایل تست)
    └── ViewModel Tests (Author, Book, Member, ...)
```

---

## 👨‍💻 توسعه‌دهنده

<p align="center">
  ساخته شده با ❤️ توسط <strong>موسی امیری مطلق</strong>
  <br/>
  .NET 10 — WPF — MVVM
</p>

---

## 📄 لایسنس

این پروژه تحت لایسنس MIT منتشر شده است.

</div>
