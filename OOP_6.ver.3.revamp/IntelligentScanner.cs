namespace Lab6_Version1
{
    public class IntelligentScanner
    {
        private int _id = 1;
        private string _model = "HealthPro 2040";
        private string _workMode = "Очікування";
        private string _userProfile = "Невідомий";

        // Поля КОМПОЗИЦІЇ
        private TissueAnalyzer _tissueAnalyzer;
        private BioCore _bioCore;
        private MicrodeficiencyModule _microdeficiencyModule;
        private PersonalAppearanceModule _appearanceModule;
        private AICore _aiCore;
        private TouchDisplay _touchDisplay;
        private FaceRecognitionModule _faceRecognition;

        // Поля АГРЕГАЦІЇ
        private HolographicVisualizer _visualizer;
        private HyperspectralCamera _hyperCam;
        private LidarScanner _lidar;
        private StereoCamera _stereoCam;
        private BiaAnalyzer _biaAnalyzer;
        private AudioModule _audioModule;
        private PowerDock _powerDock;

        public IntelligentScanner(
            HolographicVisualizer visualizer, HyperspectralCamera hyperCam, LidarScanner lidar,
            StereoCamera stereoCam, BiaAnalyzer biaAnalyzer, AudioModule audioModule, PowerDock powerDock)
        {
            // Ініціалізація Агрегації
            _visualizer = visualizer;
            _hyperCam = hyperCam;
            _lidar = lidar;
            _stereoCam = stereoCam;
            _biaAnalyzer = biaAnalyzer;
            _audioModule = audioModule;
            _powerDock = powerDock;

            // Ініціалізація Композиції (створюються строго всередині)
            _tissueAnalyzer = new TissueAnalyzer();
            _bioCore = new BioCore();
            _microdeficiencyModule = new MicrodeficiencyModule();
            _appearanceModule = new PersonalAppearanceModule();
            _aiCore = new AICore();
            _touchDisplay = new TouchDisplay();
            _faceRecognition = new FaceRecognitionModule();
        }

        public void Initialize(Service service)
        {
            _workMode = "Активний";
            service.Log($"\n=== Інтелектуальний сканер '{_model}' (ID: {_id}) ІНІЦІАЛІЗОВАНО ===");
            _powerDock.Power(service);
            _aiCore.Synchronize(service);
        }

        public void SelfDiagnostic(Service service) => service.Log("Сканер: Самодіагностика систем завершена успішно.");

        public void SwitchMode(string mode, Service service)
        {
            _workMode = mode;
            service.Log($"Сканер: Перехід у режим '{_workMode}'.");
        }

        public void Personalize(Service service) => service.Log("Сканер: Збереження персональних налаштувань профілю.");

        public virtual void RunScanningSession(EmotionSensor emotionSensor, NeuroInterface neuroInterface, Service service)
        {
            service.Log("\n--- 1. Активація та розпізнавання ---");
            _faceRecognition.Identify(service);
            _faceRecognition.ActivateSession(service);
            _userProfile = "Авторизований Користувач";
            _audioModule.VoiceResponses(service);

            service.Log("\n--- 2. Оцінка емоційного стану (АСОЦІАЦІЯ) ---");
            emotionSensor.AnalyzeMood(service);
            emotionSensor.TransmitToAI(service);
            _aiCore.Analyze(service);

            service.Log("\n--- 3. Повний 3D-скан тіла ---");
            _lidar.Build3DMap(service);
            _stereoCam.Scan(service);
            _hyperCam.IdentifyMaterials(service);

            service.Log("\n--- 4. Аналіз складу тіла та тканин ---");
            _biaAnalyzer.Measure(service);
            _biaAnalyzer.Transmit(service);
            _tissueAnalyzer.Scan(service);
            _tissueAnalyzer.Analyze(service);
            _bioCore.AnalyzeBioIndicators(service);
            _microdeficiencyModule.CompareWithNorm(service);

            service.Log("\n--- 5. Моделювання та прогнозування ---");
            _aiCore.Predict(service);
            _appearanceModule.Model(service);
            _visualizer.Visualize(service);

            service.Log("\n--- 6. Взаємодія та завершення ---");
            _touchDisplay.Output(service);
            _microdeficiencyModule.Recommend(service);
            neuroInterface.SendCommands(service);
            Personalize(service);
            SwitchMode("Очікування", service);
            _powerDock.Charge(service);
        }
    }
}