using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab_26
{
    class Box
    {
        public double Capacity { get; }
        public List<double> Items { get; }
        public double CurrentWeight { get; private set; }

        public Box(double capacity)
        {
            Capacity = capacity;
            Items = new List<double>();
            CurrentWeight = 0;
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

        public double FillRatio => CurrentWeight / Capacity;
    }

    enum PackingStrategy
    {
        FirstFit,
        BestFit
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            var itemWeights = new List<double> { 4, 8, 1, 4, 2, 1 };
            double boxCapacity = 10;
            PackingStrategy strategy = PackingStrategy.BestFit; // Change to FirstFit or BestFit

            var boxes = PackItems(itemWeights, boxCapacity, strategy);

            Console.WriteLine($"Strategy: {strategy}");
            Console.WriteLine($"Total items: {itemWeights.Count}, Total weight: {itemWeights.Sum()}");
            Console.WriteLine($"Boxes used: {boxes.Count}");
            double packedWeight = boxes.Sum(b => b.CurrentWeight);
            Console.WriteLine($"Packed weight: {packedWeight}");

            for (int i = 0; i < boxes.Count; i++)
            {
                var box = boxes[i];
                Console.WriteLine($"Box {i + 1}: Items = [{string.Join(", ", box.Items)}], " +
                                  $"Weight = {box.CurrentWeight}, Fill Ratio = {box.FillRatio:P1}");
            }

            if (Math.Abs(packedWeight - itemWeights.Sum()) > 1e-6)
                Console.WriteLine("Error: Packed weight does not match total item weight.");
            if (boxes.Any(b => b.CurrentWeight > b.Capacity))
                Console.WriteLine("Error: Box overfilled.");
        }

        static List<Box> PackItems(List<double> items, double boxCapacity, PackingStrategy strategy)
        {
            var boxes = new List<Box>();

            foreach (var weight in items)
            {
                Box chosenBox = null;

                switch (strategy)
                {
                    case PackingStrategy.FirstFit:
                        chosenBox = boxes.FirstOrDefault(b => b.TryAdd(weight));
                        break;

                    case PackingStrategy.BestFit:
                        double minSpace = double.MaxValue;
                        foreach (var box in boxes)
                        {
                            double spaceLeft = box.Capacity - box.CurrentWeight;
                            if (spaceLeft >= weight && spaceLeft - weight < minSpace)
                            {
                                minSpace = spaceLeft - weight;
                                chosenBox = box;
                            }
                        }
                        if (chosenBox != null)
                            chosenBox.TryAdd(weight);
                        break;
                }

                if (chosenBox == null)
                {
                    var newBox = new Box(boxCapacity);
                    newBox.TryAdd(weight);
                    boxes.Add(newBox);
                }
            }

            return boxes;
        }
    }
}