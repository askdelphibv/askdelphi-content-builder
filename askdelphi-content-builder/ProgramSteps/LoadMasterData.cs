using AskDelphi.Content.API;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace askdelphi_content_builder.ProgramSteps;

public class LoadMasterData(ILogger<LoadMasterData> logger) : IProgramStep<ProgramState>
{
    public async Task<ProgramState> Run(AskDelphiContentAPIContext context, ProgramState state)
    {
        // Implement loading master data logic here if needed
        return await Task.FromResult(state);
    }
}
