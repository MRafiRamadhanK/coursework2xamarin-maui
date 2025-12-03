using SQLite;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System;

namespace coursework;

public class DatabaseService
{
    SQLiteAsyncConnection _database;

    async Task Init()
    {
        if (_database is not null)
            return;

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "MHike.db3");
        _database = new SQLiteAsyncConnection(dbPath);
        await _database.CreateTableAsync<Hike>();
    }

    public async Task<int> SaveHikeAsync(Hike hike)
    {
        await Init();
        if (hike.Id != 0)
            return await _database.UpdateAsync(hike); // Update existing
        else
            return await _database.InsertAsync(hike); // Insert new
    }

    public async Task<List<Hike>> GetHikesAsync()
    {
        await Init();
        return await _database.Table<Hike>().ToListAsync();
    }

    // Tambahan untuk fitur DELETE
    public async Task<int> DeleteHikeAsync(Hike hike)
    {
        await Init();
        return await _database.DeleteAsync(hike);
    }
}