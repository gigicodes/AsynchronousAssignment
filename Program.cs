using System;
using System.Net.Http;
using System.Threading.Tasks;

class Program
{
    static readonly HttpClient client = new HttpClient();
    static async Task Main(string[] args)
    {
        var url1 = "https://jsonplaceholder.typicode.com/posts/1";
        var url2 = "https://jsonplaceholder.typicode.com/users/1";
        var url3 = "https://jsonplaceholder.typicode.com/todos/1";

        Console.WriteLine("Starting all requests...\n");

        var task1 = FetchDataAsync(url1);
        var task2 = FetchDataAsync(url2);
        var task3 = FetchDataAsync(url3);

        // Run all tasks concurrently
        var results = await Task.WhenAll(task1, task2, task3);

        Console.WriteLine("\n--- Results ---\n");

        int count = 1;
        foreach (var result in results)
        {
            Console.WriteLine($"Response {count++}:");
            Console.WriteLine(result.Substring(0, Math.Min(100, result.Length))); // print first 100 chars
            Console.WriteLine("---------------");
        }
        Console.WriteLine("Done.");
    }
    static async Task<string> FetchDataAsync(string url)
    {

        Console.WriteLine($"Starting request to {url}");

        var response = await client.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var data = await response.Content.ReadAsStringAsync();

        Console.WriteLine($"Finished request to {url}");

        return data;
    }
}