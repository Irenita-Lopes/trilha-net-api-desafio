using Microsoft.AspNetCore.Mvc;
using TrilhaApiDesafio.Models;
using TrilhaApiDesafio.Service;

namespace TrilhaApiDesafio.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TarefaController : ControllerBase
    {
        private readonly TarefaService _service;

        public TarefaController(TarefaService service)
        {
            _service = service;
        }

        [HttpGet("{id}")]
        public IActionResult ObterPorId(int id)
        {
            var tarefa = _service.ObterPorId(id);

            if (tarefa == null)
                return NotFound();

            return Ok(tarefa);

            // TODO: Buscar o Id no banco utilizando o EF
            // TODO: Validar o tipo de retorno. Se não encontrar a tarefa, retornar NotFound,
            // caso contrário retornar OK com a tarefa encontrada
        }

        [HttpGet("ObterTodos")]
        public IActionResult ObterTodos()
        {
            var tarefas = _service.ObterTodos();

            return Ok(tarefas);

            // TODO: Buscar todas as tarefas no banco utilizando o EF
        }

        [HttpGet("ObterPorTitulo")]
        public IActionResult ObterPorTitulo(string titulo)
        {
            var tarefas = _service.ObterPorTitulo(titulo);

            return Ok(tarefas);

            // TODO: Buscar  as tarefas no banco utilizando o EF, que contenha o titulo recebido por parâmetro
            // Dica: Usar como exemplo o endpoint ObterPorData
        }

        [HttpGet("ObterPorData")]
        public IActionResult ObterPorData(DateTime data)
        {
            var tarefas = _service.ObterPorData(data);

            return Ok(tarefas);

            // Dica: Usar como exemplo o endpoint ObterPorData
        }

        [HttpGet("ObterPorStatus")]
        public IActionResult ObterPorStatus(EnumStatusTarefa status)
        {
            var tarefas = _service.ObterPorStatus(status);

            return Ok(tarefas);

            // TODO: Buscar  as tarefas no banco utilizando o EF, que contenha o status recebido por parâmetro
            // Dica: Usar como exemplo o endpoint ObterPorData
        }

        [HttpPost]
        public IActionResult Criar(Tarefa tarefa)
        {
            if (tarefa.Data == DateTime.MinValue)
                return BadRequest(new { Erro = "A data da tarefa não pode ser vazia" });

            var novaTarefa = _service.Criar(tarefa);

            return CreatedAtAction(nameof(ObterPorId), new { id = novaTarefa.Id }, novaTarefa);

            // TODO: Adicionar a tarefa recebida no EF e salvar as mudanças (save changes)
        }

        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, Tarefa tarefa)
        {
            if (tarefa.Data == DateTime.MinValue)
                return BadRequest(new { Erro = "A data da tarefa não pode ser vazia" });

            var tarefaAtualizada = _service.Atualizar(id, tarefa);

            if (tarefaAtualizada == null)
                return NotFound();

            return Ok(tarefaAtualizada);

            // TODO: Atualizar as informações da variável tarefaBanco com a tarefa recebida via parâmetro
            // TODO: Atualizar a variável tarefaBanco no EF e salvar as mudanças (save changes)
        }

        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            var deletado = _service.Deletar(id);

            if (!deletado)
                return NotFound();

            return NoContent();

            // TODO: Remover a tarefa encontrada através do EF e salvar as mudanças (save changes)
        }
    }
}