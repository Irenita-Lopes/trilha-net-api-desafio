using Microsoft.EntityFrameworkCore;
using TrilhaApiDesafio.Context;
using TrilhaApiDesafio.Models;

namespace TrilhaApiDesafio.Service
{
    public class TarefaService
    {
        private readonly OrganizadorContext _context;

        public TarefaService(OrganizadorContext context)
        {
            _context = context;
        }

        public Tarefa? ObterPorId(int id)
        {
            return _context.Tarefas.FirstOrDefault(x => x.Id == id);
        }

        public List<Tarefa> ObterTodos()
        {
            return _context.Tarefas.ToList();
        }

        public List<Tarefa> ObterPorTitulo(string titulo)
        {
            return _context.Tarefas
                .Where(x => x.Titulo.Contains(titulo))
                .ToList();
        }

        public List<Tarefa> ObterPorData(DateTime data)
        {
            return _context.Tarefas
                .Where(x => x.Data.Date == data.Date)
                .ToList();
        }

        public List<Tarefa> ObterPorStatus(EnumStatusTarefa status)
        {
            return _context.Tarefas
                .Where(x => x.Status == status)
                .ToList();
        }

        public Tarefa Criar(Tarefa tarefa)
        {
            _context.Tarefas.Add(tarefa);
            _context.SaveChanges();
            return tarefa;
        }

        public Tarefa? Atualizar(int id, Tarefa tarefa)
        {
            var tarefaBanco = _context.Tarefas.Find(id);

            if (tarefaBanco == null)
                return null;

            tarefaBanco.Titulo = tarefa.Titulo;
            tarefaBanco.Descricao = tarefa.Descricao;
            tarefaBanco.Data = tarefa.Data;
            tarefaBanco.Status = tarefa.Status;

            _context.Tarefas.Update(tarefaBanco);
            _context.SaveChanges();

            return tarefaBanco;
        }

        public bool Deletar(int id)
        {
            var tarefaBanco = _context.Tarefas.Find(id);

            if (tarefaBanco == null)
                return false;

            _context.Tarefas.Remove(tarefaBanco);
            _context.SaveChanges();

            return true;
        }
    }
}