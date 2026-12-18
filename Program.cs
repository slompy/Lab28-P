// int[] numbers = { 7, -2, 5, 7, 0, -2, 9 };

// int[] source = { 3, 1, 2 };
// int[] copy = CopyArray(source);
// copy[0] = 100;
// Console.WriteLine($"Оригинал: [{string.Join(" ", source)}]");
// Console.WriteLine($"Копия: [{string.Join(" ", copy)}]");
// Console.WriteLine();

// int[] linearTest = { 4, 8, 12 };
// Console.WriteLine($"Поиск 12 в [4 8 12]: {LinearSearch(linearTest, 12)}");
// Console.WriteLine($"Поиск 12 в: {LinearSearch(new int[] { 12 }, 12)}");
// Console.WriteLine($"Поиск 7 в []: {LinearSearch(new int[0], 7)}");
// Console.WriteLine();

// int[] orderedExample = { -2, -2, 0, 5, 7, 7, 9 };
// Console.WriteLine($"Двоичный поиск -2: {BinarySearchFirst(orderedExample, -2)}");
// Console.WriteLine($"Двоичный поиск 7: {BinarySearchFirst(orderedExample, 7)}");
// Console.WriteLine($"Двоичный поиск 6: {BinarySearchFirst(orderedExample, 6)}");
// Console.WriteLine();

// int[] bubbleSorted = CopyArray(numbers);
// BubbleSort(bubbleSorted);
// Console.WriteLine($"Пузырьковая сортировка: [{string.Join(" ", bubbleSorted)}]");

// int[] selectionSorted = CopyArray(numbers);
// SelectionSort(selectionSorted);
// Console.WriteLine($"Сортировка выбором: [{string.Join(" ", selectionSorted)}]");
// Console.WriteLine($"Исходный массив: [{string.Join(" ", numbers)}]");

// int[] CopyArray(int[] numbers)
// {
//     int[] copy = new int[numbers.Length];

//     for (int i = 0; i < numbers.Length; i++)
//     {
//         copy[i] = numbers[i];
//     }

//     return copy;
// }

// int LinearSearch(int[] numbers, int target)
// {
//     for (int i = 0; i < numbers.Length; i++)
//     {
//         if (numbers[i] == target)
//         {
//             return i;
//         }
//     }

//     return -1;
// }

// int BinarySearchFirst(int[] numbers, int target)
// {
//     int left = 0;
//     int right = numbers.Length - 1;
//     int result = -1;

//     while (left <= right)
//     {
//         int middle = left + (right - left) / 2;

//         if (numbers[middle] == target)
//         {
//             result = middle;
//             right = middle - 1;
//         }
//         else if (numbers[middle] < target)
//         {
//             left = middle + 1;
//         }
//         else
//         {
//             right = middle - 1;
//         }
//     }

//     return result;
// }

// void BubbleSort(int[] numbers)
// {
//     for (int pass = 0; pass < numbers.Length - 1; pass++)
//     {
//         bool swapped = false;

//         for (int i = 0; i < numbers.Length - 1 - pass; i++)
//         {
//             if (numbers[i] > numbers[i + 1])
//             {
//                 int temp = numbers[i];
//                 numbers[i] = numbers[i + 1];
//                 numbers[i + 1] = temp;
//                 swapped = true;
//             }
//         }

//         if (!swapped)
//         {
//             break;
//         }
//     }
// }

// void SelectionSort(int[] numbers)
// {
//     for (int i = 0; i < numbers.Length - 1; i++)
//     {
//         int minIndex = i;

//         for (int j = i + 1; j < numbers.Length; j++)
//         {
//             if (numbers[j] < numbers[minIndex])
//             {
//                 minIndex = j;
//             }
//         }

//         int temp = numbers[i];
//         numbers[i] = numbers[minIndex];
//         numbers[minIndex] = temp;
//     }
// }



int count = ReadIntInRange("Количество элементов (0–20): ", 0, 20);
int[] numbers = new int[count];

for (int i = 0; i < numbers.Length; i++)
{
    numbers[i] = ReadIntInRange($"Элемент {i}: ", -100, 100);
}

int target = ReadIntInRange("Какое число найти: ", -100, 100);

int originalLinearIndex = LinearSearch(numbers, target);

int[] bubbleSorted = CopyArray(numbers);
BubbleSort(bubbleSorted);

int[] selectionSorted = CopyArray(numbers);
SelectionSort(selectionSorted);

int sortedLinearIndex = LinearSearch(bubbleSorted, target);
int sortedBinaryIndex = BinarySearchFirst(bubbleSorted, target);

Console.WriteLine();
Console.WriteLine(">>> Поиск и сортировка <<<");
Console.WriteLine();
Console.WriteLine($"Исходный массив: [{string.Join(" ", numbers)}]");
Console.WriteLine($"Пузырьковая сортировка: [{string.Join(" ", bubbleSorted)}]");
Console.WriteLine($"Сортировка выбором: [{string.Join(" ", selectionSorted)}]");
Console.WriteLine($"Исходный массив после сортировок: [{string.Join(" ", numbers)}]");
Console.WriteLine();

PrintSearchResult("Линейный поиск в исходном массиве", originalLinearIndex);
PrintSearchResult("Линейный поиск в отсортированном массиве", sortedLinearIndex);
PrintSearchResult("Двоичный поиск в отсортированном массиве", sortedBinaryIndex);
Console.WriteLine();
Console.WriteLine("Самостоятельное задание 2");

int linearIndexChecks = LinearSearchWithChecks(bubbleSorted, target, out int linearChecks);
int binaryIndexChecks = BinarySearchFirstWithChecks(bubbleSorted, target, out int binaryChecks);

PrintSearchResult("Линейный поиск в отсортированном массиве", linearIndexChecks);
Console.WriteLine($"Проверено позиций (линейный): {linearChecks}");

PrintSearchResult("Двоичный поиск в отсортированном массиве", binaryIndexChecks);
Console.WriteLine($"Проверено позиций (двоичный): {binaryChecks}");

int ReadIntInRange(string prompt, int min, int max)
{
    while (true)
    {
        Console.Write(prompt);
        string input = Console.ReadLine() ?? "";

        if (int.TryParse(input, out int value) && value >= min && value <= max)
        {
            return value;
        }

        Console.WriteLine($"Введите целое число от {min} до {max}");
    }
}

void PrintSearchResult(string title, int index)
{
    if (index == -1)
    {
        Console.WriteLine($"{title}: значение не найдено");
    }
    else
    {
        Console.WriteLine($"{title}: первый индекс {index}");
    }
}

int[] CopyArray(int[] numbers)
{
    int[] copy = new int[numbers.Length];

    for (int i = 0; i < numbers.Length; i++)
    {
        copy[i] = numbers[i];
    }

    return copy;
}

int LinearSearch(int[] numbers, int target)
{
    for (int i = 0; i < numbers.Length; i++)
    {
        if (numbers[i] == target)
        {
            return i;
        }
    }

    return -1;
}

int BinarySearchFirst(int[] numbers, int target)
{
    int left = 0;
    int right = numbers.Length - 1;
    int result = -1;

    while (left <= right)
    {
        int middle = left + (right - left) / 2;

        if (numbers[middle] == target)
        {
            result = middle;
            right = middle - 1;
        }
        else if (numbers[middle] < target)
        {
            left = middle + 1;
        }
        else
        {
            right = middle - 1;
        }
    }

    return result;
}

void BubbleSort(int[] numbers)
{
    for (int pass = 0; pass < numbers.Length - 1; pass++)
    {
        bool swapped = false;

        for (int i = 0; i < numbers.Length - 1 - pass; i++)
        {
            if (numbers[i] > numbers[i + 1])
            {
                int temp = numbers[i];
                numbers[i] = numbers[i + 1];
                numbers[i + 1] = temp;
                swapped = true;
            }
        }

        if (!swapped)
        {
            break;
        }
    }
}

void SelectionSort(int[] numbers)
{
    for (int i = 0; i < numbers.Length - 1; i++)
    {
        int minIndex = i;

        for (int j = i + 1; j < numbers.Length; j++)
        {
            if (numbers[j] < numbers[minIndex])
            {
                minIndex = j;
            }
        }

        int temp = numbers[i];
        numbers[i] = numbers[minIndex];
        numbers[minIndex] = temp;
    }
}

int LinearSearchWithChecks(int[] numbers, int target, out int checks)
{
    checks = 0;

    for (int i = 0; i < numbers.Length; i++)
    {
        checks++;
        if (numbers[i] == target)
        {
            return i;
        }
    }

    return -1;
}

int BinarySearchFirstWithChecks(int[] numbers, int target, out int checks)
{
    checks = 0;
    int left = 0;
    int right = numbers.Length - 1;
    int result = -1;

    while (left <= right)
    {
        checks++;
        int middle = left + (right - left) / 2;

        if (numbers[middle] == target)
        {
            result = middle;
            right = middle - 1;
        }
        else if (numbers[middle] < target)
        {
            left = middle + 1;
        }
        else
        {
            right = middle - 1;
        }
    }

    return result;
}
