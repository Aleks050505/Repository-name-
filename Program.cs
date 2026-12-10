/*using System.Security.Cryptography;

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
*/
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using static project_new_new.Warrior;

namespace project_new_new
{
    internal class Program
    {
        static void Main(String[] args)
        {
            // создаём объект класса Warrior
            Warrior Anton = new Warrior();

            Anton.Name = "АНтон";
            Anton.Health = 100;
            Anton.Strength = 25;

            Goblin Grib = new Goblin();

            Grib.Name = "Гриб";
            Grib.Health = 90;
            Grib.Damage = 29;

            Sword CepnoyMech = new Sword();

            CepnoyMech.Name = "Цепная пила";
            CepnoyMech.modifikator = 2;
            CepnoyMech.ves = 33;



            //вызываем на исполнение метод
            //Anton.Attack();
            //Anton.Podnat(CepnoyMech);
            Anton.Attack(Grib);
            //Grib.Attack();


        }
    }
    public class Warrior // создаём объект класса Warrior
    {
        //Свойства / ПОЛЕ / Даннные героя
        public string Name;//объявляем полей
        private int _health;
        public int Health
        {
            get { return _health; }
            set
            {
                if (value < 0)
                {
                    _health = 0;
                }
                else
                {
                    _health = value;
                }
            }
        }
        public int Strength;


        //действия над данными/ действия героя/метод
        public void Attack (Goblin enemy)//void - ничего
        {
            while(Health > 0 && enemy.Health > 0)
            {
                if( Health > 0)
                {
                    enemy.Health -= Strength;
                    Console.WriteLine($"{Name} атакует! HP противника {enemy.Health}");
                } 
                if(enemy.Health > 0)
                {
                    Health -= enemy.Damage;
                    Console.WriteLine($"{enemy.Name } атакует! HP {Name}: {Health} ");
                }
            }
           
        }

        public void Podnat(Sword Mech)
        {
            Strength += Mech.modifikator;
            Console.WriteLine($"{Name} поднял меч {Mech.Name}. Урон героя стал {Strength}");
        }

    }
    public class Sword
    {
        public string Name;
        public int modifikator;
        public int ves;
    }
    public class Goblin
    {
        public string Name;
        private int _health;
        public int Health
        {
            get { return _health; }
            set
            {
                if (value < 0)
                {
                    _health = 0;
                }
                else
                {
                    _health = value;
                }
            }
        }
        public int Damage;

        public void Attack()
        {
            Console.WriteLine($"{Name} атакует на {Damage} урона");
        }
    }
}

 