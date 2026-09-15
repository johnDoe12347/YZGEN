@extends('layouts.app')
<style>
    .my-custom-form-control {
    width: 100%;
    height: 38px;                  /* same height as default Bootstrap select */
    font-size: 1rem;               /* standard Bootstrap font size */
    padding: 0.375rem 0.75rem;     /* similar to select box padding */
    border: 1px solid #ced4da;     /* same border color */
    border-radius: 0.25rem;        /* rounded corners */
    background-color: #fff;         /* white background */
    box-shadow: inset 0 1px 2px rgba(0,0,0,.075); /* subtle inner shadow */
}

.my-custom-form-control:focus {
    outline: none;
    border-color: #86b7fe;         /* Bootstrap focus border color */
    box-shadow: 0 0 0 0.2rem rgba(13,110,253,.25); /* Bootstrap focus shadow */
}
</style>
@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')

            <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
                <p class="my-4 fw-bold" style="font-size:20px">@lang('localizationkeys.UpdateAcademicPeriod')</p>
                @include('session-messages')

                <div class="col-md-6 bg-white p-3 shadow-sm rounded">
                    <form id="updateAcademicPeriod" action="{{ route('academic.update.submit', $academic_period->id) }}"
                        method="POST">
                        @csrf
                        @method('PUT')

                        <input type="hidden" name="session_id" id="current_school_session_id"
                            value="{{ $academic_period->school_session_id ?? '' }}">

                        <div class="mb-3">
                            <label class="form-label fw-bold">@lang('localizationkeys.SemesterName')</label>
                            <input type="text" name="semester_name"
                                class="my-custom-form-control @error('semester_name') is-invalid @enderror"
                                value="{{ old('semester_name', $academic_period->semester_name) }}">

                            @error('semester_name')
                                <div class="invalid-feedback">{{ $message }}</div>
                            @enderror
                        </div>

                        <div class="mb-3">
                            <label class="form-label fw-bold">@lang('localizationkeys.StartDate')</label>
                            <input type="text" name="start_date"
                                class="my-custom-form-control @error('start_date') is-invalid @enderror"
                                value="{{ old('start_date', $academic_period->start_date ? $academic_period->start_date->format('d-m-Y') : '') }}">

                            @error('start_date')
                                <div class="invalid-feedback">{{ $message }}</div>
                            @enderror
                        </div>

                        <div class="mb-3">
                            <label class="form-label fw-bold">@lang('localizationkeys.EndDate')</label>
                            <input type="text" name="end_date" class="my-custom-form-control @error('end_date') is-invalid @enderror"
                                value="{{ old('end_date', $academic_period->end_date ? $academic_period->end_date->format('d-m-Y') : '') }}">

                            @error('end_date')
                                <div class="invalid-feedback">{{ $message }}</div>
                            @enderror
                        </div>

                        <a href="{{ route('academics.view') }}" class="btn btn-outline-secondary btn-sm action-btn">
                            @lang('localizationkeys.Back')
                        </a>

                        <button type="submit" class="btn btn-outline-primary btn-sm action-btn">
                            @lang('localizationkeys.Update')
                        </button>

                    </form>
                </div>
            </div>
        </div>
    </div>

    {{-- Update Confirmation Modal --}}
    <div class="modal fade" id="updateConfirmModal" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">

                <div class="modal-header">
                    <h5 class="modal-title">@lang('localizationkeys.Confirmation')</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                </div>

                <div class="modal-body">
                    @lang('localizationkeys.ConfirmUpdate')
                </div>

                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary action-btn btn-sm" data-bs-dismiss="modal">
                        @lang('localizationkeys.ConfirmNo')
                    </button>

                    <button type="button" class="btn btn-primary action-btn btn-sm" id="confirmUpdateBtn">
                        @lang('localizationkeys.ConfirmYes')
                    </button>
                </div>

            </div>
        </div>
    </div>

    <script>
        document.addEventListener('DOMContentLoaded', function () {

            let startDateInput = document.querySelector('input[name="start_date"]');
            let endDateInput = document.querySelector('input[name="end_date"]');

            flatpickr(startDateInput, {
                dateFormat: "d-m-Y",
                allowInput: true,
            });

            flatpickr(endDateInput, {
                dateFormat: "d-m-Y",
                allowInput: true,
            });

            let form = document.getElementById('updateAcademicPeriod');
            let confirmBtn = document.getElementById('confirmUpdateBtn');
            let modal = new bootstrap.Modal(document.getElementById('updateConfirmModal'));

            form.addEventListener('submit', function (e) {
                e.preventDefault();
                modal.show();
            });
            confirmBtn.addEventListener('click', function () {
                form.submit();
            });

        });
    </script>

@endsection