@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-2">
                    <div class="col ps-4">
                        <p class="fw-bold mb-3" style="font-size:20px">@lang('localizationkeys.EditClass')</p>
                        @include('session-messages')
                        <div class="bg-white-10 p-4" style="border-radius: 10px;">
                            <form class="row " action="{{ route('class.update') }}" method="POST">
                                @csrf
                                <input type="hidden" name="session_id" value="{{ $current_school_session_id }}">
                                <input type="hidden" name="class_id" value="{{ $class_id }}">
                                <!-- Class Name -->
                                <div class="mb-3 col-lg-6">
                                    <label for="class_name" class="form-label">@lang('localizationkeys.Class')</label>
                                    <input class="form-control" id="class_name" name="class_name" type="text"
                                        value="{{ $schoolClass->class_name }}" required>
                                </div>
                                <!-- Class Fees Type -->
                                <div class="mb-3 col-lg-6">
                                    <label for="class_fees_type"
                                        class="form-label">@lang('localizationkeys.FeesType')</label>
                                    <select class="form-select" id="class_fees_type" name="class_fees_type" required>
                                        <option value="Monthly" {{ $schoolClass->class_fees_type == 'Monthly' ? 'selected' : '' }}>@lang('localizationkeys.Monthly')</option>
                                        <option value="TheWholeYear" {{ $schoolClass->class_fees_type == 'TheWholeYear' ? 'selected' : '' }}>@lang('localizationkeys.TheWholeYear')</option>
                                    </select>
                                </div>
                                <!-- Class Fees Amount -->
                                <div class="mb-3 col-lg-6">
                                    <label for="class_fees"
                                        class="form-label">@lang('localizationkeys.SchoolFeesAmount')</label>
                                    <input type="number" class="form-control" id="class_fees" name="class_fees"
                                        value="{{ $schoolClass->class_fees }}" required>
                                </div>

                                <div class="mb-3 col-lg-6">
                                    <label for="class_fees"
                                        class="form-label">@lang('localizationkeys.FerryTakeAmount')</label>
                                    <input type="number" class="form-control" id="ferry_take_fees" name="ferry_take_fees"
                                        value="{{ $schoolClass->ferry_take_fees }}" required>
                                </div>

                                <div class="mb-3 col-lg-6">
                                    <label for="class_fees"
                                        class="form-label">@lang('localizationkeys.HostelStayAmount')</label>
                                    <input type="number" class="form-control" id="hostel_stay_fees" name="hostel_stay_fees"
                                        value="{{ $schoolClass->hostel_stay_fees }}" required>
                                </div>
                                <!-- Class Fees Due Day -->
                                <div class="mb-3 col-lg-6">
                                    <label for="class_fees_due_day"
                                        class="form-label">@lang('localizationkeys.FeesDueDays')</label>
                                    <select class="form-select" id="class_fees_due_day" name="class_fees_due_day" required>
                                        <option value="15th" {{ $schoolClass->class_fees_due_day == '15th' ? 'selected' : '' }}>@lang('localizationkeys.HalfMonth')</option>
                                        <option value="end_of_month" {{ $schoolClass->class_fees_due_day == 'end_of_month' ? 'selected' : '' }}>@lang('localizationkeys.EndOfMonth')</option>
                                    </select>
                                </div>
                                <div class="col-lg-3 mt-3">
                                    <button type="submit" class="btn btn-outline-primary ">
                                        <i class="bi bi-check2"></i> @lang('localizationkeys.Save')
                                    </button>
                                </div>
                            </form>
                        </div>
                    </div>
                </div>
                @include('layouts.footer')
            </div>
        </div>
    </div>
@endsection