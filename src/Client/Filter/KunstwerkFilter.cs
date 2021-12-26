using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Hooop.Client.Filter
{
    public class KunstwerkFilter
    {
        public event Action OnKunstwerkFilterChanged;
        private int page;
        private int amount = 12;
        private string searchName;
        private string status;
        private string category;
        private decimal? minimumPrice;
        private decimal? maximumPrice;
        private int collection;

        private void NotifyStateChanged() => OnKunstwerkFilterChanged.Invoke();

        public string SearchName
        {
            get => searchName;
            set
            {
                searchName = value;
                page = 0;

                NotifyStateChanged();
            }
        }
        
        public string Status
        {
            get => status;
            set
            {
                status = value;
                page = 0;

                NotifyStateChanged();
            }
        }

        public string Category
        {
            get => category;
            set
            {
                category = value;
                page = 0;

                NotifyStateChanged();
            }
        }

        public decimal? MinimumPrice
        {
            get => minimumPrice;
            set
            {
                minimumPrice = value;
                page = 0;

                NotifyStateChanged();
            }
        }

        public decimal? MaximumPrice
        {
            get => maximumPrice;
            set
            {
                maximumPrice = value;
                page = 0;

                NotifyStateChanged();
            }
        }

        public int Amount
        {
            get => amount;
            set
            {
                amount = value;
                NotifyStateChanged();
            }
        }

        public int Page
        {
            get => page;
            set
            {
                page = value;
                NotifyStateChanged();
            }
        }

        public int Collection
        {
            get => collection;
            set
            {
                collection = value;
                page = 0;
                NotifyStateChanged();
            }
        }
    }

}
