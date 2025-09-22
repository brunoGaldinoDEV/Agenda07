namespace Agenda07.Models
{
    public class Tempo
    {
        // Latitude e longitude 
        public double? lon { get; set; }
        public double? lat { get; set; }

        // Visibilidade 
        public int? visibility { get; set; }

        //Temperatura minima e maxima
        public double? temp_min { get; set; }
        public double? temp_max { get; set; }

        //Descrição
        public string? main { get; set; }
        public string? description { get; set; }

        //Velocidade do vento
        public double? speed { get; set; }

        //Nascer do sol e por do sol 
        public string? sunrise { get; set; }
        public string? sunset { get; set; }
    }
    
}