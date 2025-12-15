<script setup lang="ts">
    import { NTable, NButton } from 'naive-ui'
    import { toast } from 'vue3-toastify';
    import 'vue3-toastify/dist/index.css';
</script>

<template>
    <n-table :bordered="false" :single-line="false">
        <thead>
            <tr>
                <th>Номер заявки</th>
                <th>Сумма</th>
                <th>Срок займа</th>
                <th>Процентная ставка</th>
                <th>Статус</th>
                <th>Дата создания</th>
                <th>Действия</th>
            </tr>
        </thead>
        <tbody>
            <tr v-for="loan in post" :key="loan.number">
                <td>{{ loan.number }}</td>
                <td>{{ loan.amount }}</td>
                <td>{{ loan.termValue }}</td>
                <td>{{ loan.interestValue }}</td>
                <td>{{ loan.status === 0 ? "Опубликована" : "Cнята с публикации" }}</td>
                <td>{{ new Date(loan.createdAt).toLocaleString() }}</td>
                <td>
                    <n-button ghost type="primary" @click="changeStatus(loan);">
                        {{ loan.status === 0 ? "Снять с публикации" : "Опубликовать" }}
                    </n-button>
                </td>
            </tr>
        </tbody>
    </n-table>
    <RouterLink to="/create" custom v-slot="{ navigate }" class="createButton">
        <n-button role="link" @click="navigate" ghost type="info">
            Создать заявку
        </n-button>
    </RouterLink>
</template>

<script lang="ts">
    import { defineComponent } from 'vue';

    type Loan = {
        status: number,
        number: string,
        amount: string,
        termValue: number,
        interestValue: string,
        createdAt: Date,
        modifiedAt: Date
    };

    interface Data {
        post: null | Loan[]
    }

    export default defineComponent({
        data(): Data {
            return {
                post: null
            };
        },

        async created() {
            await this.fetchData();
        },

        watch: {
            '$route': 'fetchData'
        },

        methods: {
            async fetchData() {
                var response = await fetch('api/loans');
                if (response.ok) {
                    this.post = await response.json();
                }
            }
        },
    });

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
</script>

<style>
    .createButton {
        margin-top: 2em;
    }
</style>