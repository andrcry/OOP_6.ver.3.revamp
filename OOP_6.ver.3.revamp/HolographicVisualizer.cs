namespace Lab6_Version1
{
    public class HolographicVisualizer
    {
        private string _quality = "Ultra HD";
        private string _resolution = "10000x10000 px";

        public void Visualize(Service service) => service.Log($"Голограма: Візуалізація об'єкта ({_quality}).");
        public void Scale(Service service) => service.Log("Голограма: Масштабування проєкції у просторі.");
    }
}