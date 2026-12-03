
    int HP = 300;
    int HP_monster = 0;
    int damag_monster = 0;
    int damag_GG = 20;
    int mani = 0;
    for (int rum = 1; rum <= 5; rum++)
    {
        Console.WriteLine("вы вошли в комнату №" + rum);
        HP_monster = 40 + rum * 10;
        damag_monster = 10 + rum * 2;

        while (HP > 0) //цикл боя
        {
            HP_monster -= damag_GG; //атака по монстру
            Console.WriteLine("вы атаковали монстра");
            Console.WriteLine("HP монстра: " + HP_monster);
            if (HP_monster <= 0)
            {
                Console.WriteLine(" монстр погиб");
                break;
            }
            HP -= damag_monster; //атака монстра по персонажу
            Console.WriteLine("монстр атаковал вас ");
            Console.WriteLine("ваш HP: " + HP);
            if (HP <= 0)
            {
                Console.WriteLine(" вы погибли");
                break;
            }
        }
        if (HP <= 0)
        {

            break;
        }


    }
    if (HP <= 0)
    {
        Console.WriteLine(" игра окончена");

    }
    else
    {
        mani += 100;
        Console.WriteLine(" вы получили " + mani + " монет");
    }

