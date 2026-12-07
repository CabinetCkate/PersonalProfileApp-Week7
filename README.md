# PersonalProfileApp

## Сипаттамасы

PersonalProfileApp - ASP.NET Core MVC негізіндегі студенттерді басқару үлгісі. Жоба студентті іздеу және беттерге бөлу, CRUD операциялары және қауіпсіз аватар жүктеу мүмкіндігін көрсетеді.

## Талаптар

- Windows 10/11
- .NET 8 SDK
- SQLite
- Visual Studio 2022 немесе VS Code
- EF Core CLI: `dotnet tool install --global dotnet-ef`

## Клондау

```powershell
git clone https://github.com/CabinetCkate/PersonalProfileApp-Week7.git
cd PersonalProfileApp-Week7
```

## Құпия конфигурация

`appsettings.json` әзірлеуге арналған әдепкі SQLite жолын ғана қамтиды; онда құпия деректер жоқ. Өндірісте connection string-ті `ConnectionStrings__DefaultConnection` environment variable арқылы беріңіз. Мысал мәнін нақты сервердегі қорғалған конфигурацияға ауыстырыңыз:

```text
ConnectionStrings__DefaultConnection=Data Source=<қорғалған-жол>/PersonalProfileApp.db
```

PowerShell-де ағымдағы процесс үшін:

```powershell
$env:ConnectionStrings__DefaultConnection = "Data Source=<қорғалған-жол>\PersonalProfileApp.db"
```

Серверде environment variable-ды IIS/хостингтің құпия конфигурациясында орнатыңыз; оны `appsettings.json`, репозиторийге немесе жарияланатын файлдарға енгізбеңіз. Development құпияларын қажет болса User Secrets арқылы сақтаңыз. `appsettings.Production.json` ішінде тек құпия емес параметрлерді ұстаңыз.

## Дерекқорды дайындау және жариялау

Миграциялар сұрау немесе әрбір іске қосылу кезінде автоматты қолданылмайды. Қолмен жаңарту реті:

1. Қолданбаны тоқтатып, SQLite дерекқорының көшірмесін жасаңыз.
2. Көшірмені қалпына келтіруге болатынын тексеріңіз.
3. Көшірмемен сынақ ортада миграцияны тексеріңіз.
4. Нақты ортада жобаның каталогынан миграцияны қолданыңыз.
5. Қолданбаны іске қосып, негізгі smoke test сценарийлерін тексеріңіз.

```powershell
dotnet ef database update --project PersonalProfileApp --startup-project PersonalProfileApp
```

SQLite үшін қолданбаны тоқтатқаннан кейін `.db` файлын бөлек, қолжетімділігі шектелген орынға көшіріңіз. Жаңарту сәтсіз болса, қолданбаны тоқтатып, сақтық көшірмені қалпына келтіріп, алдыңғы жарияланған жинақты қайтарыңыз; мәселе анықталғанша жаңа нұсқаны қоспаңыз.

Release жинағы:

```powershell
dotnet publish PersonalProfileApp\PersonalProfileApp.csproj -c Release -o .\publish
```

Жинақты IIS-ке көшіру алдында серверде .NET 8 Hosting Bundle және ASP.NET Core Module орнатылғанын тексеріңіз. Application Pool параметрі — **No Managed Code**. App Pool identity-ге жариялау бумасына оқу/орындау құқығын, ал SQLite файлы орналасатын бөлек бумаға және `wwwroot\uploads` бумасына қажетті жазу құқығын ғана беріңіз. Дерекқорды publish бумасының ішіне орналастырмаңыз. Жариялаудан бұрын ескі нұсқа мен дерекқордың backup-ын сақтап, rollback қадамын дайындаңыз.

## Тестілеу және шектеулер

Тест сценарийлері, қайта тексеру нәтижелері және шектеулер [docs/FINAL-TEST-REPORT.md](docs/FINAL-TEST-REPORT.md) файлында берілген. Қорғау жоспары [docs/DEFENSE.md](docs/DEFENSE.md) файлында.

## Identity және рөлдер

- Тіркелу беті жаңа пайдаланушыны `Student` рөліне қосады.
- `Student` іздеу, беттеу және студент жазбаларын көру мүмкіндігіне ие.
- Тек `Admin` студент жазбаларын қосып, өзгертіп немесе өшіре алады; сервер action-дары рөлмен қорғалған.
- Қате кіру әрекеттері 5 талпыныстан кейін 15 минутқа бұғатталады.
- Қолданба іске қосылғанда `Student` және `Admin` рөлдері бар-жоғы тексеріліп, жоқ болса құрылады. Дерекқор миграциясы іске қосылған сайын автоматты орындалмайды.

Алғашқы Admin жасау үшін миграциядан кейін қорғалған ортада мына айнымалыларды бір рет беріп, қолданбаны іске қосыңыз:

```powershell
$env:AdminBootstrap__Email = "admin@example.com"
$env:AdminBootstrap__Password = "<уақытша-күрделі-құпиясөз>"
dotnet run --project PersonalProfileApp
Remove-Item Env:\AdminBootstrap__Email
Remove-Item Env:\AdminBootstrap__Password
```

Қолданба бұл email-ді `Admin` рөліне тағайындайды; бар пайдаланушы болса, құпиясөзін ауыстырмайды. Bootstrap айнымалыларын серверде тұрақты сақтамаңыз: алғашқы Admin расталған соң оларды алып тастаңыз. Қарапайым пайдаланушыны `/Account/Register` бетінде тіркеңіз; тестке арналған нақты аккаунт/құпиясөз репозиторийде сақталмайды.

## Тесттік деректер

```powershell
dotnet ef database update --project PersonalProfileApp --startup-project PersonalProfileApp
```

Миграция seed арқылы 12 студент жасайды; ол тесттік пайдаланушы аккаунттарын жасамайды.

## Іске қосу

```powershell
dotnet restore
dotnet ef database update --project PersonalProfileApp --startup-project PersonalProfileApp
dotnet run --project PersonalProfileApp
```

Браузерде іске қосу кезінде көрсетілген URL мекенжайын ашыңыз.

## Функциялар

- FirstName, LastName және Specialty өрістері бойынша іздеу
- Іздеу мәтінін Trim және бос іздеуді өңдеу
- 5 жазбадан тұратын пагинация
- Студент қосу, көру, өзгерту және өшіру
- ASP.NET Core Identity тіркелуі/кіруі және Student/Admin рөлдері
- JPEG/PNG аватарларын жүктеу
- Сурет түрі, өлшемі және magic bytes тексерісі
- Аватар жоқ жағдайда FirstName/LastName алғашқы әріптерінен белгіше
- Seed арқылы кемінде 12 тест студенті

## Бұрынғы тексеру материалдары

Бұрынғы қолмен тексеру материалдары мен скриншот сипаттамалары [docs/VERIFICATION.md](docs/VERIFICATION.md) файлында келтірілген. Қазіргі тексеру мәртебелерін [docs/FINAL-TEST-REPORT.md](docs/FINAL-TEST-REPORT.md) файлынан қараңыз.

## Скриншоттар

Қолмен тексерулердің скриншоттары `docs/screenshots/` қалтасында сақталған.

Release publish нұсқасындағы Identity кіру бетінің скриншоты: [17-identity-login.png](docs/screenshots/17-identity-login.png). Production-та авторизацияланған smoke test нәтижесі тест есебінде көрсетілген. Бұл IIS-ке жариялау емес; нақты IIS сервері бұл ортада орнатылмаған.

### 1. Бастапқы 1-бет

![1-бет](docs/screenshots/01-page-1.png)

Бірінші бетте 5 студент, аватарлардың бастапқы әріптік белгісі және «Келесі» сілтемесі көрсетілген.

### 2. Іздеу нәтижесі

![Іздеу](docs/screenshots/02-search-result.png)

«Информатика» іздеу сөзі енгізілген; іздеу өрісі мәнін сақтайды және бір ғана сәйкес студентті көрсетеді.

### 3. Бос іздеу нәтижесі

![Бос нәтиже](docs/screenshots/03-empty-result.png)

Табылмайтын іздеу сөзі үшін «Студент табылмады» хабарламасы және `Бет 1 / 1` көрсеткіші көрінеді.

### 4. Екінші бет

![2-бет](docs/screenshots/04-page-2.png)

Екінші бетте 6–10-шы студенттер және «Алдыңғы» сілтемесі шығады.

### 5. Дұрыс суретпен жүктеу

![Дұрыс аватар](docs/screenshots/05-valid-image.png)

Тестілеу студенті үшін PNG аватар жүктеліп, оның шаршыда көрсетуі және іздеу нәтижесі растаған.

### 6. Дұрыс емес кеңейтімнің қорғалған күйі

![Қате кеңейтім](docs/screenshots/06-invalid-extension.png)

`invalid-extension.txt` файлы суретке жатпайды және `.txt` кеңейтімі whitelist-те жоқ. Сондықтан бағдарламаның оны қабылдамай, `.jpg`, `.jpeg` немесе `.png` кеңейтімін сұрауы — күтілетін қауіпсіздік әрекеті, ал жүйелік қате емес.

Қосымша [таңдаудан бұрынғы скриншотта](docs/screenshots/06-invalid-extension-selected.png) файл енгізу өрісінде `invalid-extension.txt` нақты таңдалғаны көрінеді.

### 12. 2 MB шектеуі

![2 MB шектеуі](docs/screenshots/12-size-limit-selected.png)

`oversize.png` файл өлшемі 2 MB-тан асатын тест-файл болып, таңдалған күйі скриншотта көрінеді.

### 13. GIF кеңейтіміне жол бермеу

![GIF қатесі](docs/screenshots/13-gif-extension.png)

`sample.gif` таңдалғанда модель `.jpg`, `.jpeg` немесе `.png` whitelist бойынша қабылдаудан бас тартады. Бұл қате емес, орындау қауіпсіздігін қамтамасыз ететін күтілетін нәтиже.

### 14. Magic bytes тексерісі

![Magic bytes қатесі](docs/screenshots/14-magic-bytes.png)

`fake.png` PNG деп аталғанымен, мазмұны PNG сигнатурасына сәйкес келмейді; «Файлдың мазмұны PNG форматымен сәйкес емес» қатесі шығады.

### 10. Нақты JPEG суреті

![JPEG аватар](docs/screenshots/10-valid-jpeg-result.png)

`valid-jpeg.jpg` GUID атауымен сақталғаннан кейін тізімде JPEG аватар суреті `<img>` ретінде көрінеді.

### 11. Нақты PNG суреті

![PNG аватар](docs/screenshots/11-valid-png-result.png)

`valid-png.png` PNG сигнатурасын өткеннен кейін тізімде аватар суреті ретінде көрсетілген.

### 15. Edit арқылы суретті ауыстыру

![Edit суреттін ауыстыру](docs/screenshots/15-edit-before-save.png)

![Edit нәтижесі](docs/screenshots/15-edit-result.png)

Edit формасында жаңа PNG таңдалғаннан кейін Save басылғанда дерекқор жолы жаңарып, тізімде жаңа аватар көрінеді.
