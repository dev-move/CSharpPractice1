//2 * 5의 좌석을 만들어 보기

int[,] seats = new int[2, 5];

while (true)
{
    Console.WriteLine("좌석현황");

    for (int i = 0; i < seats.GetLength(0); i++)
    {
        for (int j = 0; j < seats.GetLength(1); j++)
        {
            int seatNo = i * 5 + j + 1;
            if (seats[i, j] == 0)
                Console.Write($"{seatNo,2} ");
            else
                Console.Write(" X ");
        }
        Console.WriteLine();
    }

    Console.Write("예매할 좌석을 입력하세요(1~10, 종료 = 0):");

    bool parsed = int.TryParse(Console.ReadLine(), out int input);

    if (!parsed)
    {
        Console.WriteLine("숫자를 입력해주세요");
        Console.ReadKey();
        Console.Clear();
        continue;
    }
    else if (input == 0)
    {
        Console.WriteLine("프로그램을 종료합니다.");
        break;
    }
    else if (input < 1 || input > 10)
    {
        Console.WriteLine("1부터 10사이의 숫자만 입력 가능합니다.");
        Console.ReadKey();
        Console.Clear();
    }
    else
    {
        int index = input - 1; // 배열의 index는 0부터 시작하니까
        int row = index / seats.GetLength(1);
        int col = index % seats.GetLength(1);
        if (seats[row, col] == 1)
        {
            Console.WriteLine("이미 예매된 좌석입니다.");
        }
        else
        {
            seats[row, col] = 1;
            Console.WriteLine("예매 완료!");
        }
    }
    Console.ReadKey();
}