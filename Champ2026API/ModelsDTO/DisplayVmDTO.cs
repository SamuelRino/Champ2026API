using Champ2026API.Models;

namespace Champ2026API.ModelsDTO
{
    public class DisplayVmDTO
    {
        public static int newId { get; set; } = 1;
        public int Id { get; set; }
        public int SerialNumber { get; set; }
        public string Name { get; set; } = null!;
        public int StatusId { get; set; }
        public string Model { get; set; }
        public string Location { get; set; } = null!;
        public string OperatorName { get; set; } = null!;
        public int CommunicationQuality { get; set; }
        public DateTime LastRefreshTime { get; set; }
        public int CurrentStock { get; set; }
        public int MinStock { get; set; }
        public int Bills { get; set; }
        public string BillsCount { get; set; }
        public int Coins { get; set; }
        public string CoinsCount { get; set; }
        public int Changes { get; set; }
        public string ChangesCount { get; set; }
        public string LastSale { get; set; }
        public string LastEncashment { get; set; }
        public string LastService { get; set; }
        public int BillValidatorOk { get; set; }
        public int CashlessOk {  get; set; }
        public int CashRegisterOk { get; set; }
        public int DisplayOk { get; set; }
        public int ControleMode {  get; set; }
        public int ComType { get; set; }
        public int Audit { get; set; }
        public int DifferentsSettings { get; set; }
        public int EndedTimeWork { get; set; }
        public int FarmOnline { get; set; }
        public DisplayVmDTO() { }
        public DisplayVmDTO(VendingMachine value)
        {
            Random rnd = new Random();

            Id = newId;
            newId++;
            SerialNumber = value.SerialNumber;
            Name = value.Name;
            StatusId = value.StatusId;
            Model = value.Model.Model1;
            Location = value.Location;
            OperatorName = value.Operator?.Operator1 ?? string.Empty;
            CommunicationQuality = rnd.Next(1,5);
            LastRefreshTime = DateTime.Now.AddMinutes(rnd.Next(-20,1));
            Model = value.Model?.Model1 ?? string.Empty;
            CurrentStock = rnd.Next(101);
            MinStock = rnd.Next(CurrentStock);
            Bills = rnd.Next(10000);
            Coins = rnd.Next(8000);
            Changes = rnd.Next(5000);
            if (rnd.Next(4) != 3 && Bills != 0)
            {
                BillsCount =$" ({Bills / rnd.Next(10, 51)} купюр)";
            }
            if (rnd.Next(4) != 3 && Coins != 0)
            {
                CoinsCount = $" ({Coins / rnd.Next(1, 11)} монет)";
            }
            if (rnd.Next(4) != 3 && Changes != 0)
            {
                ChangesCount = $" ({Changes / rnd.Next(1, 11)} монет)";
            }
            string[] mas = new string[] { LastSale, LastEncashment, LastService };
            
            for (int i = 0; i < mas.Length; i++)
            {
                switch (rnd.Next(4))
                {
                    case 0:
                        mas[i] = $"{rnd.Next(1, 60)}мин. назад";
                        break;
                    case 1:
                        mas[i] = $"{rnd.Next(5, 24)} часов назад";
                        break;
                    case 2:
                        mas[i] = $"{rnd.Next(2, 4)} дня назад";
                        break;
                    case 3:
                        mas[i] = $"вчера";
                        break;
                }
            }
            LastSale = mas[0];
            LastEncashment = mas[1];
            LastService = mas[2];
            BillValidatorOk = rnd.Next(2);
            CashlessOk = rnd.Next(2);
            CashRegisterOk = rnd.Next(2);
            DisplayOk = rnd.Next(2);
            ControleMode = rnd.Next(2);
            ComType = rnd.Next(3);
            Audit = rnd.Next(3);
            DifferentsSettings = rnd.Next(2);
            EndedTimeWork = rnd.Next(2);
            FarmOnline = rnd.Next(2);
        }
    }
}
