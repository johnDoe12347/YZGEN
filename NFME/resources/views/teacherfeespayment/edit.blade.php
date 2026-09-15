@extends('layouts.app')

@section('content')
<div class="container-fluid">
    <div class="row">
        @include('layouts.left-menu')

        <div class="col mt-3">
            @include('session-messages')

            <h3 class="fw-bold mb-4">@lang('localizationkeys.EditTeacherFeesPayment')</h3>
            <div class="card rounded p-4 bg-white-10">

                @if(session('success'))
                    <div class="alert alert-success">{{ session('success') }}</div>
                @endif

                <form action="{{ route('teacherfeespayment.update', $payment->id) }}" method="POST">
                    @csrf
                    @method('PUT')

                    <div class="row mb-3">
                        <div class="col-md-6">
                            <label for="teacher_id" class="form-label fw-bold">@lang('localizationkeys.Teacher')</label>
                            <select name="teacher_id" id="teacher_id" class="form-select" required>
                                <option value="">@lang('localizationkeys.SelectTeacher')</option>
                                @foreach($teachers as $teacher)
                                    <option value="{{ $teacher->id }}"
                                        data-fees="{{ $teacher->teacher_fees }}"
                                        {{ $payment->teacher_id == $teacher->id ? 'selected' : '' }}>
                                        {{ $teacher->first_name }}
                                    </option>
                                @endforeach
                            </select>
                        </div>

                        <div class="col-md-6">
                            <label for="payment_for" class="form-label fw-bold">@lang('localizationkeys.PaymentFor')</label>
                            <input type="month" name="payment_for" class="form-control"
                                value="{{ old('payment_for', $payment->payment_for) }}" required>
                        </div>
                    </div>

                    <div class="row mb-3">
                        <div class="col-md-6">
                            <label for="amount" class="form-label fw-bold">@lang('localizationkeys.Amount') (MMK)</label>
                            <input type="number" name="amount" id="amount" class="form-control"
                                value="{{ old('amount', $payment->amount) }}"
                                placeholder="Enter Amount" required min="0" step="any">
                        </div>

                        <div class="col-md-6">
                            <label for="payment_date" class="form-label fw-bold">@lang('localizationkeys.PaymentDate')</label>
                            <input type="date" name="payment_date" class="form-control"
                                value="{{ old('payment_date', $payment->payment_date) }}" required>
                        </div>
                    </div>

                    <div class="row mb-3">
                        <div class="col-md-6">
                            <label for="payment_method" class="form-label fw-bold">@lang('localizationkeys.PaymentMethod')</label>
                            <select class="form-select" id="payment_method" name="payment_method" required>
                                    <option value="Cash" {{ $payment->payment_method == "Cash" ? 'selected' : '' }}>@lang('localizationkeys.Cash')</option>
                                    <option value="Bank Transfer" {{ $payment->payment_method == "Bank Transfer" ? 'selected' : '' }}>@lang('localizationkeys.BankTransfer')</option>
                                    <option value="KPay" {{ $payment->payment_method == "KPay" ? 'selected' : '' }}>@lang('localizationkeys.KPay')</option>
                                    <option value="CBPay" {{ $payment->payment_method == "CBPay" ? 'selected' : '' }}>@lang('localizationkeys.CBPay')</option>
                                    <option value="AYApay" {{ $payment->payment_method == "AYApay" ? 'selected' : '' }}>@lang('localizationkeys.AYAPay')</option>
                                </select>
                            {{-- <select class="form-select" id="payment_method" name="payment_method" required>
                                @foreach(['Cash', 'Bank Transfer', 'KPay', 'CBPay', 'AYApay'] as $method)
                                    <option value="{{ $method }}"
                                        {{ $payment->payment_method == $method ? 'selected' : '' }}>
                                        {{ $method }}
                                    </option>
                                @endforeach
                            </select> --}}
                        </div>

                        <div class="col-md-6">
                            <label for="fees_status" class="form-label fw-bold">@lang('localizationkeys.PaymentStatus')</label>
                            <select name="fees_status" class="form-select" required>
                                <option value="paid" {{ $payment->fees_status == 'paid' ? 'selected' : '' }}>@lang('localizationkeys.Paid')</option>
                                <option value="unpaid" {{ $payment->fees_status == 'unpaid' ? 'selected' : '' }}>@lang('localizationkeys.Unpaid')
                                </option>
                            </select>
                        </div>
                    </div>

                    <div class="mb-4">
                        <label for="remarks" class="form-label fw-bold">@lang('localizationkeys.Remarks')</label>
                        <textarea name="remarks" class="form-control" rows="3"
                            placeholder="Optional...">{{ old('remarks', $payment->remarks) }}</textarea>
                    </div>

                    <div class="d-flex justify-content-start">
                        <button type="submit" class="btn btn-primary"><i class="fa-solid fa-check pe-2"></i> @lang('localizationkeys.Update')</button>
                    </div>
                </form>
            </div>
        </div>
    </div>
</div>

{{-- Auto-fill amount from selected teacher --}}
<script>
    document.addEventListener('DOMContentLoaded', function () {
        const teacherSelect = document.getElementById('teacher_id');
        const amountInput = document.getElementById('amount');

        teacherSelect.addEventListener('change', function () {
            const selected = this.options[this.selectedIndex];
            const fee = selected.getAttribute('data-fees');
            amountInput.value = fee ?? '';
        });
    });
</script>
@endsection
