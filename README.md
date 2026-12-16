# Jogo 2D em Unity

Projeto de Vitor Hens para **Unity 2017.4.40f1**. Esta versão usa as seis cenas do projeto escolar e scripts reconstruídos a partir das referências que ficaram nas cenas e no controlador de animação. Os scripts originais não estavam no repositório.

## Como jogar

1. Clone o repositório ou extraia o ZIP. Abra no Unity a pasta que contém `Assets` e `ProjectSettings`.
2. Abra `Assets/menu.unity`, clique em **Play** e selecione **Jogar** ou pressione **Enter**.
3. Explore o mapa e aproxime-se dos portais para visitar a floresta e as três arenas. Complete as quatro áreas na mesma sessão.

| Controle | Ação |
| --- | --- |
| WASD ou setas | Mover o personagem |
| E | Usar um portal próximo |
| Espaço | Atacar de perto |
| Esc | Voltar ao mapa ou, a partir do mapa, ao menu |

O menu permite regular o volume. A opção Sair funciona no executável. Voltar ao menu reinicia o progresso.

## Verificações e limites

Os sete arquivos C# foram compilados com referências Unity 2017.4.40. Foram conferidos os identificadores das seis cenas, os vínculos de scripts, os três comandos de menu e os quatro destinos dos portais. A execução no editor e a geração de um executável ainda precisam ser verificadas.

As regras de movimento livre, vida e progressão foram definidas para a reconstrução. Consulte [as notas da reconstrução](LEIA-ME.txt) para detalhes.
