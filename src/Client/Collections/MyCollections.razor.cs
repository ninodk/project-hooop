using Hooop.Shared.Collections;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hooop.Client.Collections
{
    public partial class MyCollections
    {
        [Inject] public ICollectionService CollectionService { get; set; }
        private List<CollectionDTO.Index> collections;
        public bool IsRequestingAdd { get; set; }
        public EventCallback<ChangeEventArgs> OnChangeCallback { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        protected override async Task OnInitializedAsync()
        {
            CollectionRequest.GetIndex request = new();
            var response = await CollectionService.GetIndexAsync(request);
            collections = response.Collections;
            await OnChangeCallback.InvokeAsync();
            
        }
        private void AddButtonPressed()
        {
            IsRequestingAdd = true;
        }
        private void CompleteAddRequest(MouseEventArgs e)
        {
            IsRequestingAdd = false;
            
        }


    }
}
