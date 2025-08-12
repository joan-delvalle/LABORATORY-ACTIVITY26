using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABORATORY_ACTIVITY26
{
    internal class Program
    {
        class Box
        {
            public int Id { get; private set; }
            public double Capacity { get; private set; }
            public double CurrentWeight { get; private set; }
            public List<double> Items { get; private set; }

            public Box(int id, double capacity)
            {
                Id = id;
                Capacity = capacity;
                CurrentWeight = 0;
                Items = new List<double>();
            }

            public bool TryAdd(double weight)
            {
                if (CurrentWeight + weight <= Capacity)
                {
                    Items.Add(weight);
                    CurrentWeight += weight;
                    return true;
                }
                return false;
            }

            public double FillRatio()
            {
                return CurrentWeight / Capacity;
            }
        }

            static void Main(string[] args)
            {
                Console.WriteLine(" Shipment Box Packer (Greedy) ");

                Console.Write("Enter item weights (comma separated): ");
                List<double> items = Console.ReadLine()
                    .Split(',')
                    .Select(s => double.Parse(s.Trim()))
                    .ToList();

                Console.Write("Enter box capacity: ");
                double capacity = double.Parse(Console.ReadLine());

                Console.Write("Choose strategy (first/best): ");
                string strategy = Console.ReadLine().Trim().ToLower();

                List<Box> boxes = new List<Box>();

                foreach (double item in items)
                {
                    if (strategy == "first")
                    {

                        bool placed = false;
                        foreach (var box in boxes)
                        {
                            if (box.TryAdd(item))
                            {
                                placed = true;
                                break;
                            }
                        }
                        if (!placed)
                        {
                            Box newBox = new Box(boxes.Count + 1, capacity);
                            newBox.TryAdd(item);
                            boxes.Add(newBox);
                        }
                    }
                    else if (strategy == "best")
                    {
                        Box bestBox = null;
                        double minSpaceLeft = double.MaxValue;
                        foreach (var box in boxes)
                        {
                            double spaceLeft = box.Capacity - box.CurrentWeight;
                            if (item <= spaceLeft && spaceLeft < minSpaceLeft)
                            {
                                bestBox = box;
                                minSpaceLeft = spaceLeft;
                            }
                        }
                        if (bestBox != null)
                        {
                            bestBox.TryAdd(item);
                        }
                        else
                        {
                            Box newBox = new Box(boxes.Count + 1, capacity);
                            newBox.TryAdd(item);
                            boxes.Add(newBox);
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid strategy. Use 'first' or 'best'.");
                        return;
                    }
                }

                Console.WriteLine("\n Packing Result ");
                foreach (var box in boxes)
                {
                    Console.WriteLine($"Box #{box.Id}: " +
                                      $"Items = [{string.Join(", ", box.Items)}], " +
                                      $"Total Weight = {box.CurrentWeight}, " +
                                      $"Fill Ratio = {box.FillRatio():P1}");
                }

                double totalPacked = boxes.Sum(b => b.CurrentWeight);
                Console.WriteLine($"\nTotal boxes used: {boxes.Count}");
                Console.WriteLine($"Total weight packed: {totalPacked}");
                Console.WriteLine($"Matches input total: {Math.Abs(totalPacked - items.Sum()) < 0.0001}");

            }
        
    }
}
