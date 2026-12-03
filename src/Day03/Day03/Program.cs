
int tests = 0;

var input = File.ReadAllLines("input.txt")
    .Select(line => line.ToCharArray())
    .ToArray();

Console.WriteLine(Part1(input));

return;

Test(1, """
#...#
.....
.....
.....
#...#
""");

Test(1, """
.#..#
.....
.....
.#..#
.....
""");

Test(1, """
.....
.....
.##..
.##..
.....
""");

Test(1, """
#.###
.##.#
##.##
.#.#.
.##.#
""");

Test(2, """
#..#
.##.
.##.
#..#
""");

Test(2, """
#...#
.....
..#.#
.....
#.#.#
""");

Test(2, """
#...#..
.......
..#...#
.......
#...#..
.......
..#...#
""");

Test(2, """
.##..
.##.#
.....
#.##.
..##.
""");

Test(5, """
#.#.#
.....
#.#.#
.....
#.#.#
""");

Test(30, """
#####
#####
#####
#####
#####
""");



void Test(int expected, string map, bool skip = false)
{
    if (skip) return;

    var result = Part1(map
        .Split(["\n", "\r\n"], StringSplitOptions.RemoveEmptyEntries)
        .Select(str => str.ToCharArray()).ToArray());

    var print = result == expected ? "ok" : $"fail (expected {expected}, got {result})";
    Console.WriteLine($"Test {++tests,-2}: {print}");
}

int Part1(char[][] map)
{
    Console.WriteLine(string.Join("\n", map.Select(row => new string(row))));

    // walk in row then column order and every time we encounter a tree,
    // we walk into all 4 directions.
    // i guess we can also walk diagonally? should be easy

    var squares = new HashSet<Square>();

    foreach (var (columnIndex, row) in map.Index())
    {
        foreach (var (rowIndex, loopCell) in row.Index())
        {
            if (loopCell != '#')
            {
                continue;
            }

            var currentCellCoord = new Coord(X: rowIndex, Y: columnIndex);

            // tree -> walk all directions and save all seen trees
            // ignore bounds optimizations

            var columnFriends = new HashSet<Coord>();

            // walk this column
            columnFriends.UnionWith(
                map
                    .Index()
                    .Select(row => (index: row.Index, ch: row.Item[rowIndex]))
                    .Where(cell => cell.ch == '#')
                    .Select(cell => new Coord(X: rowIndex, Y: cell.index)));

            columnFriends.ExceptWith([currentCellCoord]);

            var rowFriends = new HashSet<Coord>();

            // walk this row
            rowFriends.UnionWith(
                row
                    .Index()
                    .Where(cell => cell.Item == '#')
                    .Select(cell => new Coord(X: cell.Index, Y: columnIndex)));

            rowFriends.ExceptWith([currentCellCoord]);
            
            // oh we can just get the friends ie
            // for each column friend, for each row friend, check if their other coordinate combined
            // has a friend if so its a square

            // IMPORTANT!! IT HAS TO BE A SQUARE!! NOT A RECTANGLE!!
            // THAT MEANS!! UHHH!! 
            // both friends' distance to our current cell must be equal.

            foreach (var colCoords in columnFriends)
            {
                var (xcol, ycol) = colCoords;

                var distanceToCurrentCell = ycol > currentCellCoord.Y
                    ? ycol - currentCellCoord.Y
                    : currentCellCoord.Y - ycol;

                foreach (var rowCoords in rowFriends
                    .Where(friend => distanceToCurrentCell == (friend.X > currentCellCoord.X
                    ? friend.X - currentCellCoord.X
                    : currentCellCoord.X - friend.X)))
                {
                    var (xrow, yrow) = rowCoords;

                    // for column friends, we share the Y
                    // for row friends, we share the X
                    var desiredY = ycol;
                    var desiredX = xrow;

                    try
                    {
                        if (map[desiredY][desiredX] == '#')
                        {
                            // NOW we have a square

                            var square = Square.CreateNormalized(
                                // the foreach loop one
                                currentCellCoord,

                                // the desired one
                                new(X: desiredX, Y: desiredY),

                                // the friends
                                colCoords,
                                rowCoords
                            );

                            //Console.WriteLine();

                            //foreach (var (py, prow) in map.Index())
                            //{
                            //    foreach (var (px, pch) in prow.Index())
                            //    {
                            //        var those = new Coord[]
                            //        {
                            //            square.TopLeft,
                            //            square.TopRight,
                            //            square.BottomLeft,
                            //            square.BottomRight,
                            //        };

                            //        var pc = new Coord(px, py);

                            //        if (those.Any(c => c == pc))
                            //        {
                            //            Console.Write('X');
                            //        }
                            //        else
                            //        {
                            //            Console.Write(pch);
                            //        }
                            //    }

                            //    Console.WriteLine();
                            //}

                            squares.Add(square);
                        }
                    }
                    catch (IndexOutOfRangeException)
                    {

                    }
                }
            }
        }
    }

    return squares.Count;
}

readonly record struct Coord(int X, int Y);

readonly record struct Square(
    Coord TopLeft,
    Coord TopRight,
    Coord BottomLeft,
    Coord BottomRight)
{
    public static Square CreateNormalized(
        Coord c1,
        Coord c2,
        Coord c3,
        Coord c4)
    {
        Span<Coord> coords = [c1, c2, c3, c4];

        // sort them in the order that the square constructor expects
        coords.Sort((l, r) =>
        {
            var dy = l.Y.CompareTo(r.Y);
            if (dy != 0) return dy;
            return l.X.CompareTo(r.X);
        });

        return new Square(coords[0], coords[1], coords[2], coords[3]);
    }
}