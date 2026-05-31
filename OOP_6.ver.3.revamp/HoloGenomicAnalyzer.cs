using Lab6_Version1;

namespace Lab6_Version1
{
    // Успадкування базового класу
    public class HoloGenomicAnalyzer : IntelligentScanner
    {
        private string _dnaSequence = "Геном секвеновано (Покоління 4)";
        private string _geneticRiskFactor = "Низький";
        private string _psychologicalResonance = "Стабільний (без конфліктів)";

        // Конструктор передає модулі агрегації в базовий клас (base)
        public HoloGenomicAnalyzer(
            HolographicVisualizer visualizer, HyperspectralCamera hyperCam, LidarScanner lidar,
            StereoCamera stereoCam, BiaAnalyzer biaAnalyzer, AudioModule audioModule, PowerDock powerDock)
            : base(visualizer, hyperCam, lidar, stereoCam, biaAnalyzer, audioModule, powerDock)
        {
        }

        // Власні унікальні методи нащадка
        public void AnalyzeGenome(Service service) => service.Log($"Гологеномний аналізатор: Аналіз ДНК... {_dnaSequence}.");
        public void PredictGeneticRisks(Service service) => service.Log($"Гологеномний аналізатор: Прогноз генетичних ризиків... Фактор: {_geneticRiskFactor}.");
        public void VisualizeLifeScenarios(Service service) => service.Log("Гологеномний аналізатор: Візуалізація альтернативних сценаріїв розвитку.");
        public void DetectInternalConflicts(Service service) => service.Log($"Гологеномний аналізатор: Перевірка психологічного резонансу... Стан: {_psychologicalResonance}.");

        // Перевизначення (override) базового сеансу сканування
        public override void RunScanningSession(EmotionSensor emotionSensor, NeuroInterface neuroInterface, Service service)
        {
            // 1. Спочатку виконується стандартний сеанс базового класу
            base.RunScanningSession(emotionSensor, neuroInterface, service);

            // 2. Додаються нові розширені етапи аналізу
            service.Log("\n--- 7. РОЗШИРЕНИЙ ГОЛОГЕНОМНИЙ АНАЛІЗ (Спадкування) ---");
            AnalyzeGenome(service);
            PredictGeneticRisks(service);
            DetectInternalConflicts(service);
            VisualizeLifeScenarios(service);
        }
    }
}