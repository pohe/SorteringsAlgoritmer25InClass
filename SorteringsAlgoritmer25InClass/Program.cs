// See https://aka.ms/new-console-template for more information
using System.Diagnostics;

Console.WriteLine("Hello, World!");
int[] numbers = new int[] { 1, 4, 67, 0, 4, 20 };
// Start tidsmåling med Stopwatch
Stopwatch stopwatch = new Stopwatch(); 
stopwatch.Start();
// Kald din sorteringsalgoritme her ..... 
BubbleSort(numbers);
// Stop tidsmåling
stopwatch.Stop(); 
// Udskriv tiden, det tog at sortere arrayet
Console.WriteLine($"Tid til at sortere: {stopwatch.Elapsed.TotalMilliseconds} ms");


void BubbleSort(int[] numbers)
{
    Console.WriteLine("Skriv jeres kode her...");
}