# Dala Runner · Білім жолы
Жобаны жеке қалтаға ашыңыз. Бұрынғы жобаның үстіне көшірмеңіз. MainMenu сахнасын ашып Play басыңыз. Алғашқы сұрақ белгісі 28 метрде ортаңғы жолақта. Сол жолақпен өтсеңіз, ойын жауап бергенше тоқтайды. Дұрыс жауап 25 / 50 / 75 теңге береді. Қате жауап үшін айып жоқ. «Жалғастыру» батырмасын басыңыз.
Сұрақ банкі Assets/Resources/Dala/Questions.txt. Форматы — деңгей (0–2)|сұрақ|дұрыс жауап|қате жауап|қате жауап. Жауаптардың экрандағы орны ауысады. Жүгірудегі 1–3 сұрақ жеңіл, 4–6 орташа, кейінгілері күрделі.
Жаңартылған модельдердің көзі ArtSource/bilim.py. Алғашқы .blend мен Preview.png ескі нұсқадан қалған. Модельдерді қайта жасағанда bilim.py скриптін соңғы орында іске қосыңыз. Ойын дайын FBX файлдарын оқиды. Малдар — жол жиегіндегі статикалық 3D модельдер.

# Mac-та жылдам ашу
Архивті Downloads қалтасында ашыңыз. Finder ішінде DalaBilim қалтасында Assets, Packages, ProjectSettings тұрғанын тексеріңіз.

Unity Hub-та жобаны қосу батырмасы табылмаса, Terminal ашып, осы команданы орындаңыз. Бұл Unity Hub әдепкі орнату жолына арналған. Жоба басқа қалтада болса, соңғы жолды өзгертіңіз.

    open -n "/Applications/Unity/Hub/Editor/6000.7.1f1/Unity.app" --args -projectPath "$HOME/Downloads/DalaBilim"

Алғашқы импорт аяқталған соң Assets/DalaRunner/Scenes/MainMenu.unity файлын екі рет басып, Play таңдаңыз. Негізгі сахнадағы нысандар Play кезінде жасалады. Android модулі компьютердегі Play үшін қажет емес.

# DALA RUNNER — Ұлы дала жүйрігі
## Unity 3D мобильді ойынның толық нұсқаулығы

**Қозғалтқыш:** Unity 6.7 LTS (6000.7.1f1), Built-in Render Pipeline  
**Бағдарламалау тілі:** C#  
**Платформа:** Android, портреттік 9:16  
**Графика:** түпнұсқа өңделетін 3D FBX модельдері, Blender бастапқы файлы, PBR материал карталары.

Бұл құжат дайын ZIP жобамен бірге қолданылады. Архивте C# скрипттер, төрт Unity scene, 19 FBX, 28 текстура картасы, Blender бастапқы файлы бар. **Unity Editor және Android SDK әзірлеу ортасында жоқ болғандықтан, Unity Play Mode мен Android құрылғысында тестілеу әлі орындалған жоқ.** Модельдер Blender-де жасалып, рендерленді, FBX қайта экспортталды. Төмендегі қадамдар жергілікті компьютерде жобаны іске қосуға және APK жинауға арналған. Кодты қайта көшіріп жазу қажет емес.

## 1. Алдымен ойынды ашу

1. Unity Hub арқылы **Unity 6.7 LTS (6000.7.1f1)** редакторын орнатыңыз. Install modules кезінде **Android Build Support**, Android SDK & NDK Tools және OpenJDK компоненттерін белгілеңіз.
2. DalaBilim.zip архивін толық тарқатыңыз.
3. Unity Hub > Projects > Add > Add project from disk. DalaBilim қалтасын таңдаңыз (ішінде Assets, Packages, ProjectSettings болуы керек).
4. Unity файлдарды импорттағанша күтіңіз. FBX, текстура және қаріп автоматты импортталады. Package Manager қажетті UGUI пакетіне қол жеткізуі керек.
5. Жоғарғы мәзірде **Dala Runner > 1. Configure project and scenes** басыңыз. Бұл Android конфигурациясын, материал карталарын, Build Profiles тізімін және MainMenu сахнасын реттейді.
6. **Dala Runner > 4. Test profile and scene configuration** арқылы модельдер мен экономика ережелерінің тестін іске қосыңыз. Нақты сақталған ойын ақшасы өзгертілмейді — тест уақытша Profile объектісін пайдаланады.
7. Assets/DalaRunner/Scenes/MainMenu.unity ашып, Play басыңыз. Game View — 9:16 немесе 1080 × 1920.
8. Компьютерде бағыттауыштар немесе WASD, Space, Esc қолданылады.

Егер жоба басқа patch нұсқасына ауыстыруды сұраса, қолдағы 6.7 LTS (6000.7.1f1) patch-ін таңдап, backup сақтаңыз. URP шаблонын қоспаңыз: бұл жоба Built-in Standard материалдарын қолданады.

## 2. Ойын циклі

MainMenu → Game → кедергіден өту және теңге жинау → соқтығысу → нәтижені сақтау → Shop → сатып алу → қайта ойнау.

| Әрекет | Басқару |
|---|---|
| Сол/оң жолақ | swipe ←/→ немесе A/D, ←/→ |
| Секіру | swipe ↑ немесе W/Space/↑ |
| Сырғанау | swipe ↓ немесе S/↓ |
| Кідіріс | экрандағы Ⅱ немесе Esc |

Жүгіруші автоматты қозғалады. Тастан секіру, аласа қақпа астынан сырғанау, арбаны басқа жолақпен айналып өту керек. Жер мен объектілер Z осі бойынша артқа жылжиды, ал ойыншының Z координатасы тұрақты. Бұл ұзақ ойында координаталар қателерін азайтады.

**Ұпай:** distance × 2 + runCoins × 25. Әр монетаға бастапқыда 1 теңге беріледі. Жиналған теңге әмиянға бірден жазылады. Мәзірге шықсаңыз да теңге сақталады. Жаңа жүгіруде runCoins нөлден басталады, ал әмиян мен сатып алулар сақталады.

## 3. Дүкен және экономика

### Кейіпкерлер

| ID | Кейіпкер | Бағасы |
|---|---|---:|
| Erzhan | Ержан — дала кезбесі | 0 ₸ |
| Aiganym | Айғаным — жел жүйрігі | 350 ₸ |
| Batyr | Батыр | 800 ₸ |
| Altyn | Алтын | 550 ₸ |
| Arlan | Арлан | 1100 ₸ |

Кейіпкерді сатып алғанда әмияннан бір рет ақша шегеріледі. Сатып алынған кейіпкер қайта ақы төлемей таңдалады. Тиісті 3D FBX дүкенде көрсетіледі және келесі жүгіруде жүктеледі. Бесеуінің жылдамдығы мен hitbox-ы бірдей; артықшылықтар жаңартулар арқылы беріледі.

### Мүмкіндіктер

Бағалар ойын ішіндегі теңгемен. Нақты ақша жүйесі жоқ.

| Жаңарту | Бастапқы | 1-деңгей | 2-деңгей | 3-деңгей |
|---|---|---|---|---|
| Магнит | 8 с | 11 с / 150 ₸ | 14 с / 300 ₸ | 17 с / 450 ₸ |
| Тұмар | 10 с | 14 с / 180 ₸ | 18 с / 360 ₸ | 22 с / 540 ₸ |
| Теңге табысы | 1 ₸ | 2 ₸ / 220 ₸ | 3 ₸ / 440 ₸ | 4 ₸ / 660 ₸ |

Тұмар көрсетілген мерзім ішінде бір соқтығысудан қорғайды. Магнит жақын теңгелерді басқа жолақтан да тартады. Теңге табысы әр жиналған монетаның құнын өсіреді. Жаңартулар әр жүгіруге қолданылады және 3-деңгейде тоқтайды.

**Қайта тірілу жетоны — 120 ₸.** Қорда жетон болса, соқтығысқаннан кейін «Жалғастыру (1 жетон)» шығады. Ойыншы оны таңдаса бір жетон шегеріледі, алдыңғы кедергілер тазаланады және 2,5 с қорғаныс беріледі. Бір жүгіруде бір рет.

### Сақтау

ProfileStore.cs JSON-ды PlayerPrefs-ке жазады:
- Wallet — барлық теңге;
- Owned және Equipped — ашылған және таңдалған кейіпкер;
- MagnetLevel, ShieldLevel, CoinLevel — жаңартулар;
- Revives — жетон қоры;
- Records — TOP-10 ұпай, теңге, қашықтық;
- Sound, Vibration — баптаулар.

Бұл офлайн прототип. PlayerPrefs серверлік/шифрланған сақтау емес; нақты ақша немесе бәсекелі онлайн рейтинг қосылса серверлік тексеру қажет. Қосымша жойылғанда жергілікті прогресс өшеді.

## 4. Сахналар және Unity Hierarchy

Жобада төрт бөлек .unity сахнасы бар. Әрқайсысында Dala Scene Bootstrap GameObject және SceneBootstrap.cs. Play Mode кезінде бұл компонент камераны, жарықты, 3D модельдерді және Canvas интерфейсін жасайды.

| Scene | Негізгі объектілер | Қызметі |
|---|---|---|
| MainMenu | Menu camera, Sun, Menu landscape, Character preview, Canvas | Бастау, дүкен, рекорд, баптау |
| Shop | Character preview camera, 3D model, Canvas | Кейіпкерлер мен жаңартулар |
| Records | Landscape, Canvas, TOP-10 | Рекордтар |
| Game | RunnerGame, Player, camera, TrackSpawner world, Canvas, EventSystem | Жүгіру, жинау, пауза, нәтиже |

Play кезінде Hierarchy-де барлық жұмыс істейтін объектілер пайда болады. Edit Mode режимінде заттарды визуалды басқару үшін:

**Dala Runner > 2. Create editable 3D prefabs and art scene**

Бұл Assets/Resources/Dala/Prefabs ішінде модельдердің editable prefab нұсқасын, Assets/Resources/Dala/Materials ішінде тұрақты Unity материалдарын және ArtPreview.unity көрінісін жасайды. ArtPreview Build Profiles тізіміне кірмейді. Scene View-де модельдерді қарап, Inspector арқылы өлшемін және материалын реттей аласыз.

Gameplay сахналары алдымен Resources/Dala/Prefabs ішіндегі prefab-ты, ол жоқ болса Resources/Dala/Models ішіндегі FBX-ті жүктейді. ArtPreview-дегі prefab instance-ті өзгерткен соң Inspector > Overrides > Apply арқылы prefab-қа сақтаңыз. Негізгі модельді қайта экспорттау үшін сол аттас Resources FBX-ті ауыстырып, 2-мәзір арқылы prefab-тарды жаңартыңыз (бұрынғы prefab түзетулерін сақтаңыз). Configure командасы Resources/Dala/Materials ішінде тұрақты материалдар жасайды; Inspector-де оларды өзгерту gameplay-де де көрінеді.

## 5. Қалта құрылымы

    DalaBilim/
      Assets/
        DalaRunner/
          Scenes/       MainMenu, Shop, Records, Game
          Scripts/
            SceneBootstrap.cs
            ProfileStore.cs
            RunnerGame.cs
            RunnerController.cs
            CharacterPose.cs
            SwipeInput.cs
            TrackSpawner.cs
            ArtLibrary.cs
            GameUI.cs
            GameAudio.cs
          Editor/DalaRunnerSetup.cs
        Resources/Dala/
          Models/       19 FBX
          Textures/     28 PNG
          Fonts/        қазақша кириллица
      ArtSource/
        DalaRunner_Models.blend
        build_models.py
        optimize_fbx.py
        generate_textures.py
      Packages/manifest.json
      ProjectSettings/

## 6. Кодтардың толық рөлі

| Скрипт | Не істейді | Қай жерде |
|---|---|---|
| SceneBootstrap | Сахна атауына сәйкес объектілер мен UI | Төрт Bootstrap |
| ProfileStore / EconomyRules | Сатып алу, теңге, JSON сақтау | Бүкіл ойын |
| SwipeInput | Touch delta, бір gesture бір әрекет, keyboard | Game |
| RunnerController | Lane, X, jump, slide, кейіпкер | Player |
| CharacterPose | Адам буындарын қозғау | 3D кейіпкер |
| TrackSpawner | Жер, қауіпсіз жолақ, object pooling | Game world |
| RunnerGame | Күй, сыйлық, соқтығысу, рекорд | Game Bootstrap |
| ArtLibrary | FBX, материал, камера, күн, жер, тау | Барлық сахна |
| GameUI | Canvas, батырма, нәтиже, дүкен, рейтинг | Барлық сахна |
| GameAudio | Синтезделген дыбыс пен діріл | Оқиғалар |
| DalaRunnerSetup | Сахна конфигурациясы, prefab, тест, APK | Editor мәзірі |

Толық код архивте жеке .cs файлдар ретінде жазылған. Төмендегі қысқартылған мысалдар архитектураны түсінуге көмектеседі.

### 6.1. Бір саусақпен басқару

    Vector2 delta = end - start;
    float threshold = Mathf.Max(24, Screen.width * 0.075f);
    if (delta.sqrMagnitude >= threshold * threshold)
    {
        var action = Mathf.Abs(delta.x) > Mathf.Abs(delta.y)
            ? (delta.x > 0 ? MoveAction.Right : MoveAction.Left)
            : (delta.y > 0 ? MoveAction.Jump : MoveAction.Slide);
        Received?.Invoke(action);
    }

Нақты SwipeInput.cs touch fingerId, TouchPhase, EventSystem және бір сырғытуға бір әрекетті өңдейді.

### 6.2. Үш жолақ

    Lane = Mathf.Clamp(Lane + direction, -1, 1);
    float targetX = Lane * RunnerController.LaneWidth;
    float x = Mathf.MoveTowards(transform.position.x, targetX, dt * 13.0f);
    transform.position = new Vector3(x, JumpHeight, 0);

LaneWidth = 2.65 м; ауысу бірден телепорт емес, бірқалыпты жүреді.

### 6.3. Секіру және сырғанау

    velocity = 7.3f;                // Jump басталғанда
    velocity -= 17.5f * dt;         // гравитация
    JumpHeight = Mathf.Max(0, JumpHeight + velocity * dt);

Slide = 0.88 с. RunnerController анимациясы CharacterPose арқылы буындарды бұрады. Hit detection бөлек: кедергі алдыңғы кадрда өзінің байланыс шекарасынан алда болып, келесі кадрда сол шекарадан өтсе және бір жолақта болса, jump/slide күйін тексереді. Rigidbody импульсіне тәуелді емес, жылдамдық артса да кедергінің өтіп кетуін азайтады.

### 6.4. Экономика

    if (data.Wallet < hero.Price)
    {
        message = "Теңге жеткіліксіз";
        return false;
    }
    data.Wallet -= hero.Price;
    data.Owned.Add(id);
    data.Equipped = id;

Нақты EconomyRules.BuyHero алдымен ID мен бұрын ашылған кейіпкерді тексеріп, қайталама төлемді болдырмайды. ProfileStore.Notify арқылы сақтау орындалады.

### 6.5. Жердің шексіз қайталануы және pooling

TrackSpawner-да ұзындығы 40 метр 5 сегмент әр кадрда артқа жылжиды. Сегмент Z < -45 болса, ең алдыңғы сегментке +40 м қосып қайта орналастырылады. Кедергілер мен бонустар түрлерге бөлінген Stack<GameObject> пулынан алынады. Өтіп кеткен объект жойылмай, SetActive(false) арқылы қайта пайдаланылады.

Әр кедергі қатарында safeLane анықталып, ол жақта кедергі қойылмайды. Алғашқы жүгіруде бір кедергі, одан кейін кей қатарда екі кедергі болуы мүмкін, бірақ кемінде бір жолақ бос қалады.

## 7. 3D визуалды бөлікті жасау

Бұл нұсқаның ойын ішіндегі 3D кейіпкері мен объектілері жазық сурет емес. Барлығы көлемді геометриядан тұрады.

- Адамдар — дене пропорциясы, бөлек буындары, бас киім, шапан, етік, белдік, бет және шаш деталі бар стилизацияланған адам модельдері.
- Арба — рейка, дөңгелек, темір шеңбер, спицалар, кілем, білік.
- Арка — құмтас бағандары, глазурь тақта, алтын ою, ағаш төменгі белдеу.
- Тас — тегіс емес көлем және мүк деталі.
- Теңге — металл шеті және бедерлі ₸ белгісі.
- Киіз үй — дөңгелек қабырға, мата күмбезі, белдеу, есік, керме жіп.
- Магнит/тұмар — металл, эмаль және тас материалы.
- Жер — қиыршықты жол, шөп, көлемді тау және ауа перспективасы.

### Unity FBX және текстура импорттау

1. FBX-ті таңдаңыз: Model importer > Scale Factor 1, Preserve Hierarchy.
2. Адам моделінде SkinnedMeshRenderer/Animator емес, Rig_Hips, Rig_ThighL/R, Rig_ShinL/R, Rig_UpperArmL/R, Rig_ForearmL/R, Rig_Torso, Rig_Head буын-трансформдары қолданылады. Бөгде анимация пакеті қажет емес.
3. Texture: 512 × 512, mipmaps On, compression, Repeat.
4. *_N.png: Texture Type = Normal Map; Editor AssetPostprocessor автоматты қояды.
5. DR_ префиксі Blender және Unity материалдарының байланысы. Standard shader-ге Albedo, Normal, Metallic, Smoothness мәндері беріледі.
6. FBX пен Blender материалдарын өзіңіз өзгерте аласыз.

### Blender арқылы өзгерту

ArtSource/DalaRunner_Models.blend ашыңыз. Оның ішінде толық өңделетін бастапқы mesh пен материал карталары бар. Texture файлдары Blender ішіне pack етілген.

Қайта экспорттау қажет болса:

    python ArtSource/generate_textures.py
    blender -b -P ArtSource/build_models.py
    blender -b ArtSource/DalaRunner_Models.blend -P ArtSource/optimize_fbx.py

Python текстура генераторына NumPy, SciPy, Pillow керек. Бұл тек артты өзгертуге қажет, Unity-де ойын іске қосуға міндетті емес. FBX файлдары жобаның ішінде дайын тұр.

Модельдер ұсақ бөліктері материалдары сақталып, бір мешке немесе адам буынына біріктірілді. Draw call санын азайту үшін. Импортта материал мен буын аттарын сақтаңыз. Егер кәсіби фотографиялық адам моделі және motion-capture керек болса, өзіңіз иелік ететін/лицензияланған humanoid FBX және Animator Controller арқылы ауыстырып, CharacterPose-ты Animator параметрлеріне байланыстыра аласыз. Қазіргі адам моделі жартылай реалистік, фотосападағы скан емес.

## 8. Android APK шығару

1. Unity Hub > Installs: Android Build Support барын тексеріңіз.
2. Unity: **File > Build Profiles > Add Build Profile > Android > Switch Profile**.
3. Scenes In Build реті: MainMenu, Shop, Records, Game. Атаулар SceneManager.LoadScene арқылы қолданылады.
4. Player Settings > Other Settings: Package Name kz.dalarunner.runner, Minimum API Level Android 7.0 (API 24), Target API Automatic, Scripting Backend IL2CPP, ARM64. Default Orientation Portrait.
5. **Dala Runner > 5. Build Android APK** немесе Build Profiles > Build. Development APK Builds/DalaRunner.apk жолында жасалады.
6. Құрылғыға USB арқылы Build And Run немесе APK-ны көшіріп орнатып тексеріңіз. Android-та USB debugging/қолмен орнату рұқсатын қажетіне қарай қосыңыз. Сенімді, өзіңіз жинаған APK-ны орнатыңыз.
7. Release үшін Development Build өшіріп, тұрақты release keystore сақтап қол қойыңыз; Play Store-ға шығару бөлек талаптарға бағынады.

**APK осы жоба үшін жергілікті Unity Editor арқылы жасалады.** Архивте бұрынғы HTML/WebView APK жоқ. Қазіргі орындау ортасында Unity және Android SDK болмағандықтан APK шығарылмады.

## 9. Құрылғыда тексеру тізімі

- [ ] MainMenu, Shop, Records және Game батырмалары.
- [ ] 9:16 экранда safe area мен қазақ әріптері.
- [ ] Swipe бір қозғалысқа бір жолақ, секіру/сырғанау.
- [ ] Тас, арба, арка кедергісіне дұрыс жауап.
- [ ] Теңге әмиянда бір рет өседі, ұпай есептеледі.
- [ ] 350 ₸ жинап Айғанымды сатып алу; қайта таңдау ақы алмайды.
- [ ] Қаражат жетпесе сатып алу өтпейді.
- [ ] Жаңартулар 3-деңгейде тоқтайды.
- [ ] Жетон алу, қолдану, бір жүгіруде екінші рет қолданбау.
- [ ] Жабу/қайта ашуда әмиян, таңдалған кейіпкер, жаңарту, TOP-10 сақталады.
- [ ] Пауза және қолданба фонына кеткенде жүгіру тоқтайды.
- [ ] Android Profiler-де FPS, draw call және жад.
- [ ] APK орнату және интернетсіз тест.

## 10. Қиындықтарды шешу

**Қызғылт (pink) материалдар:** Built-in Render Pipeline арқылы ашыңыз, URP/HDRP қоспаңыз. Басқа pipeline қажет болса, Standard материалдарын сол pipeline-ге ауыстырыңыз.

**Модель көрінбейді:** FBX атауы Resources/Dala/Models ішіндегісімен бірдей болсын. Dala Runner > 4. Test ... басыңыз. Imported FBX размерін Inspector-де қараңыз.

**Swipe жоқ:** Project Settings > Player > Active Input Handling — Input Manager (Old) немесе Both. SceneBootstrap EventSystem және StandaloneInputModule жасайды.

**Қазақша әріптер жоқ:** Resources/Dala/Fonts/DalaSans және DalaSansBold ресурстарын тексеріңіз. DejaVu Sans қазақ кириллицасын қолдайды.

**Рекордты тестте тазалау:** сақталған прогресті жоғалтатынын ескеріп, PlayerPrefs-тегі осы кілтті ғана жойыңыз: DalaRunner.Unity.Profile.v1. Нақты пайдаланушыда бұл әрекет қайтарылмайды.

**FPS төмен:** Project Settings/Quality арқылы көлеңке сапасын азайтыңыз; ArtLibrary Lighting ішіндегі shadowDistance, TrackSpawner шөп санын, model/texture compression-ды реттеңіз. Нақты құрылғыда Profiler арқылы өлшеп барып өзгертіңіз.

---

**Мақсат:** оқу/демонстрацияға, одан әрі кәсіби артпен жетілдіруге болатын толық Unity 3D MVP. Графика, дүкен, прогресс, негізгі цикл және Android шығару конфигурациясы бір жобада. Unity Play Mode және Android тексерісі жергілікті редакторда орындалуы керек.
