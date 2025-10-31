var db = GamesDatabase.Load("db.json");
var arguments = Args.Get(args);
arguments.ShowInfoIfEnable();
arguments.CheckIfVariableDefine();

var downloadFolder = arguments.download == "" ? "download" : arguments.download;
if (arguments.download == "")
  Directory.CreateDirectory("download");

var id = arguments.id;
// NOTE: items is now List<GameData> thanks to the GamesDatabase.cs change.
var items = db.FindById(id);

if (!items.Any())
{
  Console.WriteLine($"⚠️ No updates found in database for ID: {id}");
  Environment.Exit(0);
}

var item = items.First();
Console.WriteLine($"🎮 Game: {item.id} - {item.name}");

if (arguments.selectMode)
{
  // ⭐ FIX: Pass items (now List<GameData>) directly.
  await InteractiveSelectAndDownload(items, downloadFolder);
}
else
{
  Console.WriteLine("\nStarting automatic download of all updates...");
  foreach (var i in items)
  {
    var foldersName = $"{downloadFolder}/{i.id} {i.name}/{i.version}/";
    var fileName = i.url.Split("/").Last();
    Directory.CreateDirectory(foldersName);
    await Fetch.To(i.url, $"{foldersName}/{fileName}");
    Console.WriteLine();
  }
}


// ⭐ FIX: Change parameter type to List<GameData>
async Task InteractiveSelectAndDownload(List<GameData> gameUpdates, string folder)
{
  Console.WriteLine($"\n📦 Found {gameUpdates.Count} available update(s):");

  for (int i = 0; i < gameUpdates.Count; i++)
  {
    var update = gameUpdates[i];
    Console.WriteLine($"  [{i + 1}] Version: {update.version} | File: {update.url.Split("/").Last()}");
  }

  Console.WriteLine("\nEnter the numbers of the updates to download, separated by commas (e.g., 1,3) or type 'all':");
  string selection = Console.ReadLine()?.Trim() ?? "";

  if (selection.Equals("all", StringComparison.OrdinalIgnoreCase))
  {
    selection = string.Join(",", Enumerable.Range(1, gameUpdates.Count));
  }

  // ⭐ FIX: Use a character array for string.Split() to resolve CS1503
  var selectedIndices = selection.Split(new char[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries)
  .Select(s => int.TryParse(s.Trim(), out int index) ? index - 1 : -1)
  .Where(i => i >= 0 && i < gameUpdates.Count)
  .Distinct()
  .OrderBy(i => i)
  .ToList();

  if (!selectedIndices.Any())
  {
    Console.WriteLine("🛑 No valid updates were selected. Exiting without downloading.");
    return;
  }

  Console.WriteLine($"\nStarting download for {selectedIndices.Count} selected update(s)...");

  foreach (int index in selectedIndices)
  {
    // ⭐ FIX: Use list indexer [] on gameUpdates (now a List<GameData>)
    var selectedUpdate = gameUpdates[index];

    var foldersName = $"{folder}/{selectedUpdate.id} {selectedUpdate.name}/{selectedUpdate.version}/";
    var fileName = selectedUpdate.url.Split("/").Last();

    Console.WriteLine($"\n⬇️ Downloading [{index + 1}] Version: {selectedUpdate.version}");

    Directory.CreateDirectory(foldersName);
    await Fetch.To(selectedUpdate.url, $"{foldersName}/{fileName}");
  }

  Console.WriteLine("\n✅ Selective downloads complete!");
}
