using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LHPet.Models;

namespace LHPet.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        Cliente cliente1 = new Cliente(1, "João Silva", "123.456.789-00", "joao.silva@email.com", "Rex");
        Cliente cliente2 = new Cliente(2, "Maria Oliveira", "987.654.321-00", "maria.oliveira@email.com", "Bella");
        Cliente cliente3 = new Cliente(3, "Carlos Santos", "456.789.123-00", "carlos.santos@email.com", "Luna");
        Cliente cliente4 = new Cliente(4, "Ana Costa", "789.123.456-00", "ana.costa@email.com", "Max");
        Cliente cliente5 = new Cliente(5, "Pedro Almeida", "321.654.987-00", "pedro.almeida@email.com", "Bolt");

        List<Cliente> listaClientes = new List<Cliente>();
        listaClientes.Add(cliente1);
        listaClientes.Add(cliente2);
        listaClientes.Add(cliente3);
        listaClientes.Add(cliente4);
        listaClientes.Add(cliente5);

        ViewBag.listaClientes = listaClientes;

        Fornecedor fornecedor1 = new Fornecedor(1, "PetShop ABC", "12.345.678/0001-00", "petshop.abc@email.com");
        Fornecedor fornecedor2 = new Fornecedor(2, "Animal Care", "98.765.432/0001-00", "animal.care@email.com");
        Fornecedor fornecedor3 = new Fornecedor(3, "Vet Clinic", "45.678.912/0001-00", "vet.clinic@email.com");
        Fornecedor fornecedor4 = new Fornecedor(4, "Pet Supplies", "78.912.345/0001-00", "pet.supplies@email.com");
        Fornecedor fornecedor5 = new Fornecedor(5, "Animal World", "32.165.498/0001-00", "animal.world@email.com");

        List<Fornecedor> listaFornecedores = new List<Fornecedor>();
        listaFornecedores.Add(fornecedor1);
        listaFornecedores.Add(fornecedor2);
        listaFornecedores.Add(fornecedor3);
        listaFornecedores.Add(fornecedor4);
        listaFornecedores.Add(fornecedor5);

        ViewBag.listaFornecedores = listaFornecedores;

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
