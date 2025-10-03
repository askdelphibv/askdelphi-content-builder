using AskDelphi.Content.API;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace askdelphi_content_builder;

public interface IProgramStep<T>
{
    Task<T> Run(AskDelphiContentAPIContext context, T state);
}
