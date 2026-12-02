
using System.Runtime.InteropServices;

var program = File.ReadAllText("input.txt");
//program = "obbvb"; // OK
//program = "roygbv"; // OK
//program = "vbgyor"; // OK 30
//program = "vvvvvv"; // OK 35

// part 2 tests
//program = "rybryb"; // OK 32
//program = "vrvbvg"; // OK 33
//program = "groovyyoyo"; // OK 55
//program = "roygbvroygbvroygbv"; // OK 103

var pattern = "roygbv".AsSpan();

{
    int position = 0;
    int distanceTraveled = 0;

    foreach (var instruction in program)
    {
        // find the next instance of instruction in pattern starting from index
        bool found = false;

        var distanceThisTurn = distanceTraveled;

        for (int i = position + 1; i < pattern.Length; i++)
        {
            distanceTraveled++;

            var current = pattern[i];

            if (current == instruction)
            {
                position = i;
                found = true;
                break;
            }
        }

        if (!found)
        {
            for (int i = 0; i < pattern.Length; i++)
            {
                distanceTraveled++;

                var current = pattern[i];

                if (current == instruction)
                {
                    position = i;
                    break;
                }
            }
        }

        Console.WriteLine(
            "position: " + pattern[position] +
            ", distance: " + distanceTraveled +
            ", distance this turn: " + (distanceTraveled - distanceThisTurn));
    }

    Console.WriteLine(distanceTraveled);
}

// part 2

{

    var pool = program
        .GroupBy(instr => instr)
        .ToDictionary(group => group.Key, group => group.Count());

    int position = 0;
    int distanceTraveled = 0;

    var newProgram = new char[program.Length];

    // always start from r
    newProgram[0] = 'r';
    pool['r']--;

    foreach (var (index, instruction) in newProgram.Index())
    {
        if (index == newProgram.Length - 1) break;

        // find the further instruction from the current one
        // first check if theres any current ones left
        // if not, walk backwards to find the first one left

        var candidateInstruction = instruction;

        var bail = 100;

        while (true)
        {
            // i write a lot of bugs
            bail--;
            if (bail < 0)
            {
                throw new Exception();
            }

            ref var pooledInstruction = ref CollectionsMarshal.GetValueRefOrAddDefault(pool, candidateInstruction, out _);
            if (pooledInstruction > 0)
            {
                pooledInstruction--;
                newProgram[index + 1] = candidateInstruction;
                break;
            }

            // that one is used up -> take the previous one
            var candidateIndex = pattern.IndexOf(candidateInstruction);
            if (candidateIndex == 0)
            {
                candidateInstruction = pattern[^1];
            }
            else
            {
                candidateInstruction = pattern[candidateIndex - 1];
            }
        }
    }

    Console.WriteLine($"Rearranged {program} to {new string(newProgram)}");

    foreach (var instruction in newProgram.AsSpan())
    {
        // find the next instance of instruction in pattern starting from index
        bool found = false;

        var distanceThisTurn = distanceTraveled;

        for (int i = position + 1; i < pattern.Length; i++)
        {
            distanceTraveled++;

            var current = pattern[i];

            if (current == instruction)
            {
                position = i;
                found = true;
                break;
            }
        }

        if (!found)
        {
            for (int i = 0; i < pattern.Length; i++)
            {
                distanceTraveled++;

                var current = pattern[i];

                if (current == instruction)
                {
                    position = i;
                    break;
                }
            }
        }
    }

    Console.WriteLine(distanceTraveled);
}
