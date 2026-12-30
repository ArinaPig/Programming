//Практическая работа 8. Паук и муха

using System;
using System.Globalization;

class Prac8
{
  static void Main()
  {
    int[] room = ReadNumbers();
    int[] spider = ReadNumbers();
    int[] fly = ReadNumbers();

    double best = double.PositiveInfinity;
    bool[] visited = new bool[6];
    int[,] edgeMin = new int[5, 2];
    int[,] edgeMax = new int[5, 2];
    int[] faceCoordinates = { 0, room[0], 0, room[1], 0, room[2] };

    for (int face = 0; face < 6; face++)
    {
      int axis = face / 2;
      if (spider[axis] != faceCoordinates[face])
        continue;

      int xAxis = (axis + 1) % 3;
      int yAxis = (axis + 2) % 3;
      int[,] directions = new int[3, 2];
      directions[xAxis, 0] = 1;
      directions[yAxis, 1] = 1;
      int[] start = { spider[xAxis], spider[yAxis] };
      visited[face] = true;
      Search(face, new int[2], directions, start, 0);
      visited[face] = false;
    }

    Console.WriteLine(best.ToString("F3", CultureInfo.InvariantCulture));

    void Search(int face, int[] origin, int[,] directions, int[] start, int depth)
    {
      int axis = face / 2;
      if (fly[axis] == faceCoordinates[face])
      {
        int[] delta = new int[2];
        for (int i = 0; i < 2; i++)
        {
          int end = origin[i];
          for (int j = 0; j < 3; j++)
            end += directions[j, i] * fly[j];

          delta[i] = end - start[i];
        }

        double distance = Math.Sqrt(delta[0] * delta[0] + delta[1] * delta[1]);
        if (distance < best && CrossesEdges(start, delta, depth))
          best = distance;

        return;
      }

      for (int nextFace = 0; nextFace < 6; nextFace++)
      {
        int nextAxis = nextFace / 2;
        if (nextAxis == axis || visited[nextFace])
          continue;

        int edgeAxis = 3 - axis - nextAxis;
        int direction = face % 2 == nextFace % 2 ? -1 : 1;
        int[] nextOrigin = new int[2];
        int[,] nextDirections = new int[3, 2];

        for (int i = 0; i < 2; i++)
        {
          int edgeStart = origin[i] + directions[nextAxis, i] * faceCoordinates[nextFace];
          int edgeEnd = edgeStart + directions[edgeAxis, i] * room[edgeAxis];
          edgeMin[depth, i] = Math.Min(edgeStart, edgeEnd);
          edgeMax[depth, i] = Math.Max(edgeStart, edgeEnd);

          nextDirections[edgeAxis, i] = directions[edgeAxis, i];
          nextDirections[axis, i] = directions[nextAxis, i] * direction;
          nextOrigin[i] = edgeStart - nextDirections[axis, i] * faceCoordinates[face];
        }

        visited[nextFace] = true;
        Search(nextFace, nextOrigin, nextDirections, start, depth + 1);
        visited[nextFace] = false;
      }
    }

    bool CrossesEdges(int[] start, int[] delta, int count)
    {
      double first = 0;
      for (int edge = 0; edge < count; edge++)
      {
        double last = 1;
        for (int i = 0; i < 2; i++)
        {
          int min = edgeMin[edge, i];
          int max = edgeMax[edge, i];
          if (delta[i] == 0)
          {
            if (start[i] < min || start[i] > max)
              return false;

            continue;
          }

          double t1 = (double)(min - start[i]) / delta[i];
          double t2 = (double)(max - start[i]) / delta[i];
          first = Math.Max(first, Math.Min(t1, t2));
          last = Math.Min(last, Math.Max(t1, t2));
          if (first > last)
            return false;
        }
      }
      return true;
    }

    static int[] ReadNumbers()
    {
      string line = Console.ReadLine()!;
      string[] data = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
      int[] numbers = new int[data.Length];
      for (int i = 0; i < data.Length; i++)
        numbers[i] = Convert.ToInt32(data[i]);

      return numbers;
    }
  }
}
