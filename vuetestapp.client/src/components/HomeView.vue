<script setup lang="ts">
  import type { DataTableColumns, DataTableFilterState, DataTableBaseColumn } from 'naive-ui'
  import { NDataTable, NButton, NInputNumber, NP } from 'naive-ui'
  import type { FilterOptionValue } from 'naive-ui/es/data-table/src/interface';
  import { onMounted, h, ref, reactive, type Ref } from 'vue'
  import { toast } from 'vue3-toastify';
  import 'vue3-toastify/dist/index.css';

  type Loan = {
    status: number,
    number: string,
    amount: string,
    termValue: number,
    interestValue: string,
    createdAt: Date,
    modifiedAt: Date
  };

  function changeStatus(loan: Loan) {
    const newStatus = loan.status === 0 ? 1 : 0;

    const promise = new Promise<Loan>(function (resolve, reject) {
      const requestOptions = {
        method: 'PATCH'
      };
      fetch(`/api/loans/${loan.number}?status=${newStatus}`, requestOptions).then(response => {
        if (response.ok) {
          resolve(response.json());
        }
        else {
          reject(Error(response.statusText));
        }
      }, reject);
    });

    promise.then((newLoan) => Object.assign(loan, newLoan));

    toast.promise(
      promise,
      {
        pending: 'Подождите...',
        success: 'Статус обновлен!',
        error: 'Произошла ошибка!',
      },
      {
        theme: 'dark',
        position: toast.POSITION.BOTTOM_CENTER,
      },
    );
  }

  function setMinMaxFilter(column: DataTableBaseColumn<Loan>, rangeRef: Ref<[number | null, number | null]>) {
    column.renderFilterMenu = (actions: { hide: () => void }) => {
      return h('div', { style: 'padding: 1em;' }, [
        h(NP, null, { default: () => 'Фильтр диапазона' }),
        h('div', { style: 'display: flex; gap: 1em;' }, [
          h(NInputNumber, {
            placeholder: 'Min',
            buttonPlacement: "both",
            value: rangeRef.value[0],
            onUpdateValue: (v: number | null) => {
              rangeRef.value[0] = v;
            },
            style: 'width: 100%;'
          }),
          h(NInputNumber, {
            placeholder: 'Max',
            buttonPlacement: "both",
            value: rangeRef.value[1],
            onUpdateValue: (v: number | null) => {
              rangeRef.value[1] = v;
            },
            style: 'width: 100%;'
          }),
        ]),
        h('div', { style: 'margin-top: 1em; display: flex; gap: 2em; justify-content: center;' }, [
          h(NButton, {
            onClick: () => {
              rangeRef.value = [null, null];
              column.filterOptionValue = null;
              actions.hide();
              handleFiltersAsync();
            }
          }, {
            default: () => 'Очистить'
          }),
          h(NButton, {
            type: 'primary',
            onClick: () => {
              column.filterOptionValue = rangeRef.value[0] || rangeRef.value[1];
              actions.hide();
              handleFiltersAsync();
            }
          }, {
            default: () => 'Подтвердить'
          }),
        ])
      ]);
    };
  }

  const statusFilter = ref<FilterOptionValue[] | FilterOptionValue | null | undefined>(null);
  const amountFilterRange = ref<[number | null, number | null]>([null, null]);
  const termFilterRange = ref<[number | null, number | null]>([null, null]);

  const amountColumn = reactive<DataTableBaseColumn<Loan>>({
    title: 'Сумма',
    key: 'amount',
    filter: true
  });
  setMinMaxFilter(amountColumn, amountFilterRange);


  const termColumn = reactive<DataTableBaseColumn<Loan>>({
    title: 'Срок займа',
    key: 'termValue',
    filter: true
  });
  setMinMaxFilter(termColumn, termFilterRange);

  const columns = reactive<DataTableColumns<Loan>>([{
    title: 'Номер заявки',
    key: 'number'
  },
    amountColumn,
    termColumn,
  {
    title: 'Процентная ставка',
    key: 'interestValue'
  }, {
    title: 'Статус',
    key: 'status',
    render(loan: Loan) {
      return loan.status === 0 ? "Опубликована" : "Cнята с публикации";
    },
    filterOptions: [
      {
        label: 'Опубликована',
        value: 0
      },
      {
        label: 'Cнята с публикации',
        value: 1
      }
    ],
    filter: true
  }, {
    title: 'Дата создания',
    key: 'createdAt',
    render(loan: Loan) {
      return new Date(loan.createdAt).toLocaleString();
    }
  }, {
    title: 'Действия',
    key: 'actions',
    render(loan: Loan) {
      return h(
        NButton,
        {
          ghost: true,
          type: 'primary',
          onClick: () => changeStatus(loan)
        },
        { default: () => loan.status === 0 ? "Снять с публикации" : "Опубликовать" }
      )
    }
  }]);

  async function handleFiltersAsync() {
    loading.value = true;

    const [minAmount, maxAmount] = amountFilterRange.value;
    const [minTerm, maxTerm] = termFilterRange.value;

    let responseUrl = "api/loans/filter?";
    if (statusFilter.value instanceof Array) {
      statusFilter.value.map((status) => {
        responseUrl += `status=${status}&`;
      });
    } else if (statusFilter.value) {
      responseUrl += `status=${statusFilter.value}&`;
    }
    if (minAmount) {
      responseUrl += `minAmount=${minAmount}&`;
    }
    if (maxAmount) {
      responseUrl += `maxAmount=${maxAmount}&`;
    }
    if (minTerm) {
      responseUrl += `minTerm=${minTerm}&`;
    }
    if (maxTerm) {
      responseUrl += `maxTerm=${maxTerm}&`;
    }
    responseUrl = responseUrl.slice(0, -1);
    var response = await fetch(responseUrl);
    if (response.ok) {
      data.value = await response.json();
    } else {
      data.value = [];
    }

    loading.value = false;
  }

  const handleFiltersChange = (filters: DataTableFilterState, initiatorColumn: DataTableBaseColumn) => {
    statusFilter.value = filters.status;
    handleFiltersAsync();
  };

  const data = ref<Loan[]>([]);
  const loading = ref(true);

  async function fetchData() {
    loading.value = true;
    var response = await fetch('api/loans');
    if (response.ok) {
      data.value = await response.json();
    } else {
      data.value = [];
    }
    loading.value = false;
  }

  onMounted(() => {
    fetchData();
  });
</script>

<template>
  <n-data-table :columns="columns"
                :data="data"
                :loading="loading"
                :pagination="false"
                :remote="true"
                @update:filters="handleFiltersChange"
                :bordered="false"
                :single-line="false"
                :scroll-x="768" />
  <RouterLink to="/create" custom v-slot="{ navigate }" class="createButton">
    <n-button role="link" @click="navigate" ghost type="info">
      Создать заявку
    </n-button>
  </RouterLink>
</template>

<style>
  .createButton {
    margin-top: 2em;
  }
</style>
