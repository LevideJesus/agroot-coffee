using System.Net.Http.Json;

var client = new HttpClient();
client.BaseAddress = new Uri("http://localhost:5136/");


var counter = 0;
while (true)
{
    var reading = new
    {
        deviceId = "sim-01",
        airTemp  = Math.Round(18 + Random.Shared.NextDouble() * (24 - 18), 1),
        airHumidity = Math.Round(50 + Random.Shared.NextDouble() * (80 - 50), 1),
        soilTemp = Math.Round(16 + Random.Shared.NextDouble() * (24 - 16), 1),
        soilMoisture = Random.Shared.Next(30, 70 + 1),
        plantSignalMv = Math.Round(5 + Random.Shared.NextDouble() * (20 - 5), 1),
    };

    var response = await client.PostAsJsonAsync("api/readings", reading);

    counter++;

    Console.WriteLine($"#{counter} Status: {response.StatusCode}");
    await Task.Delay(5000);
}