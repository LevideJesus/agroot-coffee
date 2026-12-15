using System.Net.Http.Json;

var mode = args.Length > 0 ? args[0] : "normal";
Console.WriteLine($"Mode: {mode}");

var client = new HttpClient();
client.BaseAddress = new Uri("http://localhost:5136/");


var counter = 0;
while (true)
{
    var reading = new
    {
        deviceId = "sim-01",
        airTemp = mode switch
        {
            "frost" => RandomDouble(0, 4),
            "heat" => RandomDouble(28, 35),
            _ => RandomDouble(18, 24)
        },
        airHumidity = RandomDouble(50, 80),
        soilTemp = RandomDouble(16, 24),
        soilMoisture = mode == "dry"
            ? Random.Shared.Next(10, 29 + 1)
            : Random.Shared.Next(30, 70 + 1),
        plantSignalMv = RandomDouble(5, 20),
    };

    var response = await client.PostAsJsonAsync("api/readings", reading);

    counter++;

    Console.WriteLine($"#{counter} Status: {response.StatusCode}");
    await Task.Delay(5000);
}

double RandomDouble(double min, double max) => Math.Round(min + Random.Shared.NextDouble() * (max - min), 1);
