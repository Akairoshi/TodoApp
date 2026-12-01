using TodoApi.BusinessLogic.Dto;
using TodoApi.DataAccess.Models;

namespace TodoApi.BusinessLogic.Mapping;

internal static class NoteMappings
{
    public static NoteDto ToDto(this NoteModel note) =>
        new(note.ItemId, note.Name, note.Text, note.Created, note.Updated);
}
