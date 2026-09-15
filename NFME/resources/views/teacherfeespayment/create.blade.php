@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')

            <div class="col mt-3">
                @include('session-messages')

                <h3 class="fw-bold mb-4">@lang('localizationkeys.CreateTeacherFeesPayment')</h3>
                <div class="card rounded p-4 bg-white-10">

                    @if(session('success'))
                        <div class="alert alert-success">{{ session('success') }}</div>
                    @endif

                    <form action="{{ route('teacherfeespayment.store') }}" method="POST">
                        @csrf

                        <div class="row mb-3">
                            <div class="col-md-6">
                                <label for="teacher_id" class="form-label fw-bold">@lang('localizationkeys.Teacher')</label>
                                <select name="teacher_id" id="teacher_id" class="form-select" required>
                                    <option value="">@lang('localizationkeys.SelectTeacher')</option>
                                    @foreach($teachers as $teacher)
                                        <option value="{{ $teacher->id }}" data-fees="{{ $teacher->teacher_fees }}">
                                            {{ $teacher->first_name }}
                                        </option>
                                    @endforeach
                                </select>
                            </div>

                            <div class="col-md-6">
                                <label for="payment_for"
                                    class="form-label fw-bold">@lang('localizationkeys.PaymentFor')</label>
                                <input type="month" name="payment_for" class="form-control" required>
                            </div>
                        </div>

                        <div class="row mb-3">
                            <div class="col-md-6">
                                <label for="amount" class="form-label fw-bold">@lang('localizationkeys.Amount')
                                    (MMK)</label>
                                <input type="number" name="amount" id="amount" class="form-control"
                                    placeholder="Enter Amount" required min="0" step="any">
                            </div>

                            <div class="col-md-6">
                                <label for="payment_date"
                                    class="form-label fw-bold">@lang('localizationkeys.PaymentDate')</label>
                                <input type="date" name="payment_date" class="form-control" required>
                            </div>
                        </div>

                        <div class="row mb-3">
                            <div class="col-md-6">
                                <label for="payment_method"
                                    class="form-label fw-bold">@lang('localizationkeys.PaymentMethod')</label>
                                <select class="form-select" id="payment_method" name="payment_method" required>
                                    <option value="Cash">@lang('localizationkeys.Cash')</option>
                                    <option value="Bank Transfer">@lang('localizationkeys.BankTransfer')</option>
                                    <option value="KPay">@lang('localizationkeys.KPay')</option>
                                    <option value="CBPay">@lang('localizationkeys.CBPay')</option>
                                    <option value="AYApay">@lang('localizationkeys.AYAPay')</option>
                                </select>
                            </div>

                            <div class="col-md-6">
                                <label for="fees_status"
                                    class="form-label fw-bold">@lang('localizationkeys.PaymentStatus')</label>
                                <select name="fees_status" class="form-select" required>
                                    <option value="paid">@lang('localizationkeys.Paid')</option>
                                    <option value="unpaid">@lang('localizationkeys.Unpaid')</option>
                                </select>
                            </div>
                        </div>

                        <div class="mb-4">
                            <label for="remarks" class="form-label fw-bold">@lang('localizationkeys.Remarks')</label>
                            <textarea name="remarks" class="form-control" rows="3" placeholder="Optional..."></textarea>
                        </div>

                        <div class="d-flex justify-content-start">
                            <button type="submit" class="btn btn-primary"><i
                                    class="fa-solid fa-check pe-2"></i>@lang('localizationkeys.Save')</button>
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