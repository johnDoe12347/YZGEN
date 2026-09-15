@extends('layouts.app')

@section('content')
<div class="container-fluid">
    <div class="row">
        @include('layouts.left-menu')
        <div class="col mt-3">
            <h3 class="fw-bold mb-4">@lang('localizationkeys.CreateTeacherFeesPayment')</h3>
            <div class="card rounded p-4 bg-white-10">
                @if ($errors->any())
                    <div class="alert alert-danger">
                        <ul>
                            @foreach ($errors->all() as $error)
                                <li>{{ $error }}</li>
                            @endforeach
                        </ul>
                    </div>
                @endif

                @if(session('success'))
                    <div class="alert alert-success alert-dismissible fade show" role="alert">
                        {{ session('success') }}
                        <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
                    </div>
                @endif


                <form action="{{ route('teacherfeespayment.store') }}" method="POST" enctype="multipart/form-data">
                    @csrf

                    {{-- Teacher & Payment For --}}
                    <div class="row mb-3">
                        <div class="col-md-6">
                            <label for="teacher_id" class="form-label fw-bold">@lang('localizationkeys.Teacher')</label>
                            <select name="teacher_id" id="teacher_id" class="form-select" required>
                                <option value="">@lang('localizationkeys.SelectTeacher')</option>
                                @foreach($teachers as $teacher)
                                    <option value="{{ $teacher->id }}" 
                                        data-fees="{{ $teacher->teacher_fees }}"
                                        {{ old('teacher_id') == $teacher->id ? 'selected' : '' }}>
                                        {{ $teacher->first_name }}
                                    </option>
                                @endforeach
                            </select>
                        </div>

                        <div class="col-md-6">
                            <label for="payment_for" class="form-label fw-bold">@lang('localizationkeys.PaymentFor')</label>
                            <input type="month" name="payment_for" class="form-control" required
                                value="{{ old('payment_for') }}">
                        </div>
                    </div>

                    {{-- Amount & Payment Date --}}
                    <div class="row mb-3">
                        <div class="col-md-6">
                            <label for="amount" class="form-label fw-bold">@lang('localizationkeys.Amount') (MMK)</label>
                            <input readonly type="number" name="amount" id="amount" class="form-control" 
                                placeholder="Enter Amount" required min="0" step="any" value="{{ old('amount') }}">
                        </div>

                        <div class="col-md-6">
                            <label for="payment_date" class="form-label fw-bold">@lang('localizationkeys.PaymentDate')</label>
                            <input type="text" id="payment_date" autocomplete="off" name="payment_date" 
                                class="form-control" placeholder="dd/mm/yyyy" value="{{ old('payment_date') }}" required>
                        </div>
                    </div>

                    {{-- Payment Method & Status --}}
                    <div class="row mb-3">
                        <div class="col-md-6">
                            <label for="payment_method" class="form-label fw-bold">@lang('localizationkeys.PaymentMethod')</label>
                            <select class="form-select" id="payment_method" name="payment_method" required>
                                <option value="Cash" {{ old('payment_method') == 'Cash' ? 'selected' : '' }}>@lang('localizationkeys.Cash')</option>
                                <option value="Bank Transfer" {{ old('payment_method') == 'Bank Transfer' ? 'selected' : '' }}>@lang('localizationkeys.BankTransfer')</option>
                                <option value="KPay" {{ old('payment_method') == 'KPay' ? 'selected' : '' }}>@lang('localizationkeys.KPay')</option>
                                <option value="CBPay" {{ old('payment_method') == 'CBPay' ? 'selected' : '' }}>@lang('localizationkeys.CBPay')</option>
                                <option value="AYApay" {{ old('payment_method') == 'AYApay' ? 'selected' : '' }}>@lang('localizationkeys.AYAPay')</option>
                            </select>
                        </div>

                        <div class="col-md-6">
                            <label for="fees_status" class="form-label fw-bold">@lang('localizationkeys.PaymentStatus')</label>
                            <select name="fees_status" class="form-select" required>
                                <option value="paid" {{ old('fees_status') == 'paid' ? 'selected' : '' }}>@lang('localizationkeys.Paid')</option>
                                <option value="unpaid" {{ old('fees_status') == 'unpaid' ? 'selected' : '' }}>@lang('localizationkeys.Unpaid')</option>
                            </select>
                        </div>
                    </div>

                    <div class="row mb-3">
                        <div class="col-md-6">
                              {{-- Remarks --}}
                            <div class="mb-4">
                                <label for="remarks" class="form-label fw-bold">@lang('localizationkeys.Remarks')</label>
                                <textarea name="remarks" class="form-control" rows="3" placeholder="Optional...">{{ old('remarks') }}</textarea>
                            </div>
                        </div>
                        <div class="col-md-6">
                            {{-- Upload Receipt --}}
                                <label for="received_img_url" class="form-label">@lang('localizationkeys.UploadReceipt')</label>
                                <div class="upload-container">
                                    <img id="previewEventImage" src="{{ old('received_img_url', '/public/preview.svg') }}" alt="Preview" style="width:100px; height:100px">
                                    <input class="form-control" type="file" id="received_img_url" name="received_img_url" accept="image/*">
                                </div>
                        </div>
                        </div>
                    </div>


                    {{-- Buttons --}}
                    <div class="d-flex justify-content-start">
                        <button type="submit" class="btn btn-outline-primary">@lang('localizationkeys.Save')</button>
                        <a href="{{ route('teacherfeespayment.list', request()->query()) }}" class="ms-2 btn btn-outline-danger">@lang('localizationkeys.Cancel')</a>
                    </div>
                </form>
            </div>
        </div>
    </div>
</div>
<script>
document.addEventListener('DOMContentLoaded', function () {
    const teacherSelect = document.getElementById('teacher_id');
    const amountInput = document.getElementById('amount');

    // Auto-fill amount when selecting teacher
    function updateAmount() {
        const selected = teacherSelect.options[teacherSelect.selectedIndex];
        const fee = selected.getAttribute('data-fees');
        amountInput.value = fee ?? '';
    }

    teacherSelect.addEventListener('change', updateAmount);

    // If old teacher exists, trigger change to pre-fill amount
    const oldTeacherId = "{{ old('teacher_id') }}";
    const oldAmount = "{{ old('amount') }}";
    if(oldTeacherId) {
        teacherSelect.value = oldTeacherId;
        if(oldAmount) {
            amountInput.value = oldAmount; // Keep user-modified amount if any
        } else {
            updateAmount(); // Otherwise, use teacher's fee
        }
    }

    // Preview uploaded receipt
    document.getElementById('received_img_url').addEventListener('change', function(event) {
        const file = event.target.files[0];
        const previewImage = document.getElementById('previewEventImage');
        if(file) {
            const reader = new FileReader();
            reader.onload = function(e) {
                previewImage.src = e.target.result;
            };
            reader.readAsDataURL(file);
        } else {
            previewImage.src = '/public/preview.svg';
        }
    });

    // Initialize flatpickr with old value
    flatpickr("#payment_date", {
        enableTime: false,
        dateFormat: "d/m/Y",
        defaultDate: "{{ old('payment_date') }}"
    });
});
</script>
@endsection
