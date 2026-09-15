@extends('layouts.app')

@section('content')
<div class="container-fluid">
    <div class="row justify-content-start">
        @include('layouts.left-menu')

        <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
            <h3 class="my-4">@lang('localizationkeys.UpdateAcademicPeriod')</h3>
            @include('session-messages')

            <div class="col-md-6 bg-white p-3 shadow-sm rounded">
                    <form action="{{ route('academic.update.submit', $academic_period->id) }}"method="POST">
                    @csrf
                    @method('PUT')
                    <input type="hidden" name="session_id" id="current_school_session_id" value="{{ $academic_period->school_session_id ?? '' }}">
                    <div class="mb-3">
                        <label class="form-label fw-bold">@lang('localizationkeys.SemesterName')</label>
                        <input type="text" 
                               name="semester_name" 
                               class="form-control @error('semester_name') is-invalid @enderror" 
                               value="{{ old('semester_name', $academic_period->semester_name) }}" >
                        @error('semester_name')
                            <div class="invalid-feedback">{{ $message }}</div>
                        @enderror
                    </div>

                    <div class="mb-3">
                        <label class="form-label fw-bold">@lang('localizationkeys.StartDate')</label>
                        <input type="text" 
                               name="start_date" 
                               class="form-control @error('start_date') is-invalid @enderror" 
                               value="{{ old('start_date', $academic_period->start_date ? $academic_period->start_date->format('d-m-Y') : '') }}">
                        @error('start_date')
                            <div class="invalid-feedback">{{ $message }}</div>
                        @enderror
                    </div>

                    <div class="mb-3">
                        <label class="form-label fw-bold">@lang('localizationkeys.EndDate')</label>
                        <input type="text" 
                               name="end_date" 
                               class="form-control @error('end_date') is-invalid @enderror" 
                               value="{{ old('end_date', $academic_period->end_date ? $academic_period->end_date->format('d-m-Y') : '') }}">
                        @error('end_date')
                            <div class="invalid-feedback">{{ $message }}</div>
                        @enderror
                    </div>
                    <a href="{{ route('academics.view') }}" class="btn btn-outline-secondary">
                        @lang('localizationkeys.Back')
                    </a>
                        <button type="submit" class="btn btn-primary">
                            @lang('localizationkeys.Update')
                        </button>
                    </div>
                </form>
            </div>
        </div>
    </div>
</div>
<script>
    document.addEventListener('DOMContentLoaded', function () {
        var startDateInput = document.querySelector('input[name="start_date"]');
        var endDateInput = document.querySelector('input[name="end_date"]');

        flatpickr(startDateInput, {
            dateFormat: "d-m-Y",
            allowInput: true,
        });

        flatpickr(endDateInput, {
            dateFormat: "d-m-Y",
            allowInput: true,
        });
    });
</script>
@endsection
