using EscolaSimples.Models;
using Microsoft.AspNetCore.Mvc;

namespace EscolaSimples.Controllers
{
    public class AlunoController : Controller
    {
        // GET: Aluno/Criar
        // Exibe o formulário em branco para cadastro
        public IActionResult Criar()
        {
            // Retorna a View com um modelo vazio
            return View(new Aluno());
        }

        // POST: Aluno/Criar
        // Recebe os dados do formulário preenchido
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Criar(Aluno aluno)
        {
            // Verifica se o modelo é válido (validações de Data Annotations)
            if (!ModelState.IsValid)
            {
                // Se há erros de validação, retorna a View com os dados preenchidos
                return View(aluno);
            }

            // Simula o processamento/salvamento
            TempData["Sucesso"] = $"Aluno '{aluno.Nome}' (Matrícula: {aluno.Matricula}) cadastrado com sucesso!";
            
            // Redireciona para evitar resubmissão em caso de F5
            return RedirectToAction("Sucesso");
        }

        // GET: Aluno/Sucesso
        // Exibe mensagem de sucesso após cadastro
        public IActionResult Sucesso()
        {
            return View();
        }
    }
}