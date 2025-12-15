<script setup lang="ts">
  import { NForm, NFormItem, NInput, NInputNumber, NButton, type FormInst, type FormRules } from 'naive-ui'
  import { toast } from 'vue3-toastify';
  import { ref } from 'vue'
  import { useRouter } from 'vue-router'

  const router = useRouter();

  type FormModel = {
    number: string,
    amount: number | null,
    termValue: number | null,
    interestValue: number | null
  };

  const formRef = ref<FormInst | null>(null)
  const formValue = ref<FormModel>({
    number: '',
    amount: null,
    termValue: null,
    interestValue: null
  });

  const rules: FormRules = {
    number: {
      required: true,
      message: 'Введите номер заявки',
      trigger: 'blur'
    },
    amount: {
      type: 'number',
      required: true,
      message: 'Сумма должна быть > 0',
      trigger: 'blur'
    },
    termValue: {
      type: 'number',
      required: true,
      message: 'Срок займа должен быть > 0',
      trigger: 'blur'
    },
    interestValue: {
      type: 'number',
      required: true,
      message: 'Процентная ставка должна быть > 0',
      trigger: 'blur'
    },
  }

  function submit(e: MouseEvent) {
    e.preventDefault()
    formRef.value?.validate((errors) => {
      if (!errors) {
        const promise = new Promise(function (resolve, reject) {
          const requestOptions = {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(formValue.value)
          };
          fetch('api/loans', requestOptions).then(response => {
            if (response.ok) {
              resolve(response.statusText);
            }
            else {
              reject(Error(response.statusText));
            }
          }, reject);
        });

        promise.then(() => router.push("/"));

        toast.promise(
          promise,
          {
            pending: 'Подождите...',
            success: 'Заявка создана!',
            error: 'Произошла ошибка!',
          },
          {
            theme: 'dark',
            position: toast.POSITION.BOTTOM_CENTER,
          },
        );
      }
      else {
        console.log(errors);
      }
    })
  }
</script>

<template>
  <div class="flexCenter">
    <n-form ref="formRef"
            :model="formValue"
            :rules="rules">
      <n-form-item label="Номер заявки" path="number">
        <n-input v-model:value="formValue.number" placeholder="Номер заявки" />
      </n-form-item>
      <n-form-item label="Сумма" path="amount">
        <n-input-number :min="0.001" v-model:value="formValue.amount" placeholder="Сумма" button-placement="both" />
      </n-form-item>
      <n-form-item label="Срок займа" path="termValue">
        <n-input-number :min="1" v-model:value="formValue.termValue" placeholder="Срок займа" button-placement="both" />
      </n-form-item>
      <n-form-item label="Процентная ставка" path="interestValue">
        <n-input-number :min="0.001" v-model:value="formValue.interestValue" placeholder="Процентная ставка" button-placement="both" />
      </n-form-item>
      <n-form-item class="flexCenter">
        <div class="flexCenter formButton">
          <RouterLink to="/" custom v-slot="{ navigate }">
            <n-button role="link" @click="navigate" ghost type="info">
              Назад
            </n-button>
          </RouterLink>
          <n-button ghost type="success" @click="submit">
            Сохранить
          </n-button>
        </div>
      </n-form-item>
    </n-form>
  </div>
</template>


<style>
  .flexCenter {
    display: flex;
    justify-content: center;
  }

  .formButton {
    gap: 1.5em;
  }
</style>
