using DataServiceLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace DataServiceLayer;

public class DataService : IDataService
{
    private readonly ImdbContext _context;

    public DataService(ImdbContext context)
    {
        _context = context;
    }

    public int GetTitlesCount()
    {
        return _context.Titles.Count();
    }

    public IList<Title> GetTitles(int page, int pageSize)
    {
        return _context.Titles
            .OrderBy(x => x.TConst)
            .Skip(page * pageSize)
            .Take(pageSize)
            .ToList();
    }

    public Title? GetTitle(string tconst)
    {
        return _context.Titles.FirstOrDefault(x => x.TConst == tconst);
    }

    public IList<Title> GetTitlesByType(string titleType, int page, int pageSize)
    {
        return _context.Titles
            .Where(x => x.TitleType == titleType)
            .OrderBy(x => x.TConst)
            .Skip(page * pageSize)
            .Take(pageSize)
            .ToList();
    }

    public int GetPersonsCount()
    {
        return _context.Persons.Count();
    }

    public IList<Person> GetPersons(int page, int pageSize)
    {
        return _context.Persons
            .OrderBy(x => x.NConst)
            .Skip(page * pageSize)
            .Take(pageSize)
            .ToList();
    }

    public Person? GetPerson(string nconst)
    {
        return _context.Persons.FirstOrDefault(x => x.NConst == nconst);
    }

    public IList<TitlePerson> GetPersonTitles(string nconst)
    {
        return _context.TitlePersons
            .Where(x => x.NConst == nconst)
            .OrderBy(x => x.Ordering)
            .ToList();
    }

    public IList<TitlePerson> GetTitleCast(string tconst)
    {
        return _context.TitlePersons
            .Where(x => x.TConst == tconst)
            .OrderBy(x => x.Ordering)
            .ToList();
    }

    public IList<TitleGenre> GetTitleGenres(string tconst)
    {
        return _context.TitleGenres
            .Where(x => x.TConst == tconst)
            .ToList();
    }

    public TitleRating? GetTitleRating(string tconst)
    {
        return _context.TitleRatings.FirstOrDefault(x => x.TConst == tconst);
    }

    public IList<Title> SimpleSearch(string searchString, int userId)
    {
        var results = _context.Titles
            .Where(x => (x.PrimaryTitle != null && x.PrimaryTitle.ToLower().Contains(searchString.ToLower())) ||
                       (x.OriginalTitle != null && x.OriginalTitle.ToLower().Contains(searchString.ToLower())))
            .Take(50)
            .ToList();

        LogSearchHistory(userId, searchString, "simple", results.Count);
        return results;
    }

    public IList<Title> StructuredSearch(string title, string plot, string characters, string personNames, int userId)
    {
        var query = _context.Titles.AsQueryable();

        if (!string.IsNullOrEmpty(title))
        {
            query = query.Where(x => (x.PrimaryTitle != null && x.PrimaryTitle.ToLower().Contains(title.ToLower())) ||
                                    (x.OriginalTitle != null && x.OriginalTitle.ToLower().Contains(title.ToLower())));
        }

        var results = query.Take(50).ToList();

        var searchQuery = $"title:{title}|plot:{plot}|characters:{characters}|persons:{personNames}";
        LogSearchHistory(userId, searchQuery, "structured", results.Count);

        return results;
    }

    public IList<Person> SearchPersons(string searchString)
    {
        return _context.Persons
            .Where(x => x.PrimaryName != null && x.PrimaryName.ToLower().Contains(searchString.ToLower()))
            .Take(50)
            .ToList();
    }

    public void LogSearchHistory(int userId, string searchQuery, string searchType, int resultsCount)
    {
        var searchHistory = new SearchHistory
        {
            UserId = userId,
            SearchQuery = searchQuery,
            SearchType = searchType,
            SearchedAt = DateTime.UtcNow
        };

        _context.SearchHistories.Add(searchHistory);
        _context.SaveChanges();
    }

    public User? GetUser(string username)
    {
        return _context.Users.FirstOrDefault(x => x.Username == username);
    }

    public User? GetUser(int userId)
    {
        return _context.Users.FirstOrDefault(x => x.UserId == userId);
    }

    public User CreateUser(string username, string email, string passwordHash)
    {
        var user = new User
        {
            Username = username,
            Email = email,
            PasswordHash = passwordHash,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        _context.SaveChanges();
        return user;
    }

    public bool ValidateUserCredentials(string username, string passwordHash)
    {
        var user = _context.Users.FirstOrDefault(x => x.Username == username);
        return user != null && user.PasswordHash == passwordHash;
    }

    public IList<UserRating> GetUserRatings(int userId)
    {
        return _context.UserRatings
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.RatedAt)
            .ToList();
    }

    public UserRating? GetUserRating(int userId, string tconst)
    {
        return _context.UserRatings.FirstOrDefault(x => x.UserId == userId && x.TitleTConst == tconst);
    }

    public UserRating CreateUserRating(int userId, string tconst, int rating)
    {
        var userRating = new UserRating
        {
            UserId = userId,
            TitleTConst = tconst,
            Rating = rating,
            RatedAt = DateTime.UtcNow
        };

        _context.UserRatings.Add(userRating);
        _context.SaveChanges();
        return userRating;
    }

    public bool UpdateUserRating(int ratingId, int newRating)
    {
        var rating = _context.UserRatings.FirstOrDefault(x => x.RatingId == ratingId);
        if (rating == null) return false;

        rating.Rating = newRating;
        rating.RatedAt = DateTime.UtcNow;
        return _context.SaveChanges() > 0;
    }

    public bool DeleteUserRating(int ratingId)
    {
        var rating = _context.UserRatings.FirstOrDefault(x => x.RatingId == ratingId);
        if (rating == null) return false;

        _context.UserRatings.Remove(rating);
        return _context.SaveChanges() > 0;
    }

    public IList<UserBookmark> GetUserBookmarks(int userId)
    {
        return _context.UserBookmarks
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .ToList();
    }

    public UserBookmark CreateBookmark(int userId, string titleTconst, string bookmarkType, string folder, string notes)
    {
        var bookmark = new UserBookmark
        {
            UserId = userId,
            TitleTConst = titleTconst,
            BookmarkType = bookmarkType,
            Folder = folder,
            Notes = notes,
            CreatedAt = DateTime.UtcNow
        };

        _context.UserBookmarks.Add(bookmark);
        _context.SaveChanges();
        return bookmark;
    }

    public bool DeleteBookmark(int bookmarkId)
    {
        var bookmark = _context.UserBookmarks.FirstOrDefault(x => x.BookmarkId == bookmarkId);
        if (bookmark == null) return false;

        _context.UserBookmarks.Remove(bookmark);
        return _context.SaveChanges() > 0;
    }

    public IList<SearchHistory> GetUserSearchHistory(int userId)
    {
        return _context.SearchHistories
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.SearchedAt)
            .Take(20)
            .ToList();
    }

    public IList<Profession> GetProfessions()
    {
        return _context.Professions.OrderBy(x => x.ProfessionName).ToList();
    }

    public IList<PersonProfession> GetProfessionsByPerson(string nconst)
    {
        return _context.PersonProfessions.Where(x => x.NConst == nconst).ToList();
    }

    public IList<TitleAka> GetAkasByTitle(string tconst)
    {
        return _context.TitleAkas.Where(x => x.TitleId == tconst).ToList();
    }

    public IList<TitleEpisode> GetEpisodesByTitle(string tconst)
    {
        return _context.TitleEpisodes.Where(x => x.ParentTConst == tconst).ToList();
    }

    public TitleEpisode? GetEpisode(string tconst)
    {
        return _context.TitleEpisodes.FirstOrDefault(x => x.TConst == tconst);
    }

    public IList<UserNote> GetUserNotes(int userId)
    {
        return _context.UserNotes
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.UpdatedAt)
            .ToList();
    }

    public UserNote? GetUserNote(int noteId)
    {
        return _context.UserNotes.FirstOrDefault(x => x.NoteId == noteId);
    }

    public UserNote CreateUserNote(int userId, string titleTconst, string noteText)
    {
        var note = new UserNote
        {
            UserId = userId,
            TitleTConst = titleTconst,
            NoteText = noteText,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.UserNotes.Add(note);
        _context.SaveChanges();
        return note;
    }

    public bool UpdateUserNote(int noteId, string noteText)
    {
        var note = _context.UserNotes.FirstOrDefault(x => x.NoteId == noteId);
        if (note == null) return false;

        note.NoteText = noteText;
        note.UpdatedAt = DateTime.UtcNow;
        return _context.SaveChanges() > 0;
    }

    public bool DeleteUserNote(int noteId)
    {
        var note = _context.UserNotes.FirstOrDefault(x => x.NoteId == noteId);
        if (note == null) return false;

        _context.UserNotes.Remove(note);
        return _context.SaveChanges() > 0;
    }

    public IList<Genre> GetGenres()
    {
        return _context.Genres.OrderBy(x => x.GenreName).ToList();
    }
}