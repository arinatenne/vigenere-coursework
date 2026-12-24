using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;

var baseUrl = "http://localhost:5000/api";
var http = new HttpClient();
string? token = null;

while (true)
{
    Console.WriteLine("\n1. Регистрация\n2. Логин\n3. Шифровать\n4. Дешифровать\n0. Выход");
    Console.Write("Выбор: ");
    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            {
                Console.Write("Логин: "); var u = Console.ReadLine();
                Console.Write("Пароль: "); var p = Console.ReadLine();
                var body = JsonConvert.SerializeObject(new { username = u, password = p });
                var resp = await http.PostAsync($"{baseUrl}/auth/register",
                    new StringContent(body, Encoding.UTF8, "application/json"));
                Console.WriteLine(await resp.Content.ReadAsStringAsync());
                break;
            }
        case "2":
            {
                Console.Write("Логин: "); var u = Console.ReadLine();
                Console.Write("Пароль: "); var p = Console.ReadLine();
                var body = JsonConvert.SerializeObject(new { username = u, password = p });
                var resp = await http.PostAsync($"{baseUrl}/auth/login",
                    new StringContent(body, Encoding.UTF8, "application/json"));
                var json = await resp.Content.ReadAsStringAsync();
                Console.WriteLine(json);
                if (resp.IsSuccessStatusCode)
                {
                    dynamic? obj = JsonConvert.DeserializeObject(json);
                    token = obj?.token;
                    Console.WriteLine("Токен получен.");
                }
                break;
            }
        case "3":
        case "4":
            {
                if (token == null) { Console.WriteLine("Сначала войди!"); break; }
                Console.Write("Текст: "); var text = Console.ReadLine() ?? "";
                Console.Write("Ключ: "); var key = Console.ReadLine() ?? "";
                var body = JsonConvert.SerializeObject(new { text, key });
                var req = new HttpRequestMessage(HttpMethod.Post,
                    $"{baseUrl}/cipher/{(choice == "3" ? "encrypt" : "decrypt")}");
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                req.Content = new StringContent(body, Encoding.UTF8, "application/json");
                var resp = await http.SendAsync(req);
                Console.WriteLine(await resp.Content.ReadAsStringAsync());
                break;
            }
        case "0": return;
    }
}