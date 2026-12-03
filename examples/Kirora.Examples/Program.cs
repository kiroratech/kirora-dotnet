using Kirora;

var kirora = new KiroraClient(); // Reads KIRORA_API_KEY.

var caller = await kirora.GetMeAsync();
Console.WriteLine($"Connected to workspace {caller.Workspace.Name}.");
