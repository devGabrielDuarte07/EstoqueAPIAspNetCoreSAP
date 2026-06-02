using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("produtos")]
public class ProdutoController : ControllerBase
{
    private readonly ProdutoService _produtoService;

    public ProdutoController(ProdutoService produtoService)
    {
        _produtoService = produtoService;
    }

    [HttpPost]
    public async Task<ActionResult<Produto>> Cadastrar(
        [FromBody] ProdutoDTO dto)
    {
        var produto = await _produtoService.Cadastrar(dto);

        return Ok(produto);
    }

    [HttpGet]
    public async Task<ActionResult<List<Produto>>> Listar()
    {
        var produtos = await _produtoService.Listar();

        return Ok(produtos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Produto>> BuscarPorId(long id)
    {
        var produto = await _produtoService.BuscarPorId(id);

        return Ok(produto);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Produto>> Atualizar(
        long id,
        [FromBody] ProdutoDTO dto)
    {
        var produto = await _produtoService.Atualizar(id, dto);

        return Ok(produto);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<string>> Deletar(long id)
    {
        await _produtoService.Deletar(id);

        return Ok("Produto deletado com sucesso");
    }
}