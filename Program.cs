
    int HP = 100;
    int HP_monster = 0;
    int damag_monster = 0;
    int damag_GG = 20;
    int mani = 0;
    for (int rum = 1; rum <= 5; rum++)
    {
        Console.WriteLine("========вы вошли в комнату №" + rum + "==========");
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
                mani += 10 * rum;
                Console.WriteLine(" ------вы получили " + 10 * rum + "монет------");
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
        Console.WriteLine(" ========= игра окончена =========");
        mani -= 25;
        Console.WriteLine(" вы потеряли 25 монет");
        Console.WriteLine("У вас на счете: " + mani);

    }
    else
    {
        mani += 100;
        Console.WriteLine(" ========вы прошли уровень=========");
        Console.WriteLine(" вам на счет добавлино +100 монет");
        Console.WriteLine(" итого монет: " + mani);
    }

