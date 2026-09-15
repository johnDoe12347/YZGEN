@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')

            <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
                <p class="mt-3 fw-bold" style="font-size:20px">@lang('localizationkeys.AcademicPeriod')</p>
                @include('session-messages')
                <div class=" col-md-6 bg-white p-3 shadow-sm rounded">
                    <input type="hidden" name="session_id" id="current_school_session_id"
                        value="{{ $academic_period->school_session_id ?? '' }}">
                    <div class="mb-3">
                        <label class="form-label fw-bold">@lang('localizationkeys.SemesterName')</label>
                        <input type="text" class="form-control" value="{{ $academic_period->semester_name ?? '-' }}"
                            disabled>
                    </div>

                    <div class="mb-3">
                        <label class="form-label fw-bold">@lang('localizationkeys.StartDate')</label>
                        <input type="text" class="form-control"
                            value="{{ $academic_period && $academic_period->start_date ? $academic_period->start_date->format('d-m-Y') : '-' }}"
                            disabled>
                    </div>

                    <div class="mb-3">
                        <label class="form-label fw-bold">@lang('localizationkeys.EndDate')</label>
                        <input type="text" class="form-control"
                            value="{{ $academic_period && $academic_period->end_date ? $academic_period->end_date->format('d-m-Y') : '-' }}"
                            disabled>
                    </div>
                    <a href="{{ route('academic.setting') }}" class="btn btn-outline-secondary btn-sm action-btn">
                        @lang('localizationkeys.Back')
                    </a>
                    <a href="{{ route('academic.edit', $academic_period->id) }}"
                        class="btn btn-outline-primary btn-sm action-btn">@lang('localizationkeys.Edit')</a>
                </div>
            </div>
        </div>
    </div>
@endsection