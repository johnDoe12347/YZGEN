@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')

            <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
                <p class="mt-3 fw-bold" style="font-size:20px">@lang('localizationkeys.UpdateAcademicPeriod')</p>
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
                                class="form-control @error('semester_name') is-invalid @enderror"
                                value="{{ old('semester_name', $academic_period->semester_name) }}">

                            @error('semester_name')
                                <div class="invalid-feedback">{{ $message }}</div>
                            @enderror
                        </div>

                        <div class="mb-3">
                            <label class="form-label fw-bold">@lang('localizationkeys.StartDate')</label>
                            <input type="text" name="start_date"
                                class="form-control @error('start_date') is-invalid @enderror"
                                value="{{ old('start_date', $academic_period->start_date ? $academic_period->start_date->format('d-m-Y') : '') }}">

                            @error('start_date')
                                <div class="invalid-feedback">{{ $message }}</div>
                            @enderror
                        </div>

                        <div class="mb-3">
                            <label class="form-label fw-bold">@lang('localizationkeys.EndDate')</label>
                            <input type="text" name="end_date" class="form-control @error('end_date') is-invalid @enderror"
                                value="{{ old('end_date', $academic_period->end_date ? $academic_period->end_date->format('d-m-Y') : '') }}">

                            @error('end_date')
                                <div class="invalid-feedback">{{ $message }}</div>
                            @enderror
                        </div>

                        <a href="{{ route('academic.setting') }}" class="btn btn-outline-secondary btn-sm action-btn">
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