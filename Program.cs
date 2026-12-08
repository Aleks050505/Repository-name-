using System.Security.Cryptography;

namespace project_new_new
{
     internal class Program
    {      
        static void Main(string[] args)
        {
            //батарея
            Battery myBattery = new Battery();

            myBattery.Name = "HEV-Cell";
            myBattery.Charge = 15;


            //гравипушка
            GravityGun gun = new GravityGun();

            gun.InstalledBattery = myBattery;

            //Зарядная станция Альянса
            Charger station = new Charger();

            station.Power = 50;



            //вызываем на исполнение метод
            myBattery.PrintStatus();
            gun.Shoot();
            gun.Shoot();
            station.ChargeBattery(myBattery);
            gun.Shoot();
        }


    }
    //грвипушка
    public class GravityGun
    {
        public Battery InstalledBattery;
    
        //Стреляет
     public void Shoot()
        {
            if(InstalledBattery != null && InstalledBattery.Charge >= 10)
            {
                InstalledBattery.Charge -= 10;
                Console.WriteLine("Бах! Объект отброшен");
            }
            else
            {
                Console.WriteLine("Осечка! Нет заряда.");
            }    
        }
    
    }
    
    //батарея
    public class Battery
    {
       public string Name;
        public int Charge;

        //показывает статус
        public void PrintStatus()
        {
            Console.WriteLine($"{Name}: заряд {Charge}");
        }
        //заряжаем гравипушку 
       

    }

    //Зарядная станция
    public class Charger
    {
        public int Power;
    
        public void ChargeBattery(Battery battery)
        {
            Power -= 20;
            battery.Charge += 20;
            Console.WriteLine($"Вы подзарядились! теперь ваш запас энэргии: {battery.Charge}");
        }
    }   

}
