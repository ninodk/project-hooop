using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Hooop.Client.Filter;
using Hooop.Shared.Collections;
using Microsoft.AspNetCore.Components;

namespace Hooop.Client.Filter
{
    public partial class FiltersKunstwerken
    {
        [Parameter] public KunstwerkFilter Filter { get; set; }

        private IEnumerable<CollectionDTO.Index> collections;
        protected override async Task OnInitializedAsync()
        {
            collections = await CollectionService.GetIndexAsync();
        }
    }
}
