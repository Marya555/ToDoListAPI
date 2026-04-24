using ToDoList.Models.Entities;

namespace ToDoList.Models.DTOs.ComentarioDto
{
    public static class ComentarioMapper
    {
        public static ComentarioResponseDto ToResponse(this Comentario c) => new()
        {
            Id = c.Id,
            Conteudo = c.Conteudo,
            CriadoEm = c.CriadoEm,
            TarefaId = c.TarefaId,
            UsuarioId = c.UsuarioId
        };

        public static Comentario ToEntity(this ComentarioCreateDto dto, Guid tarefaId, Guid usuarioId) => new()
        {
            Id = Guid.NewGuid(),
            Conteudo = dto.Conteudo.Trim(),
            CriadoEm = DateTime.UtcNow,
            TarefaId = tarefaId,
            UsuarioId = usuarioId
        };
    }
}