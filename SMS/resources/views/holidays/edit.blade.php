@extends('layouts.app')

@section('content')
<div class="container-fluid">
    <div class="row justify-content-start">
        @include('layouts.left-menu')
        <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
            <div class="row pt-2 mx-auto">
                <div class="col ">
                    <p class="display-6 my-2 fw-bold" style="font-size: 20px"><i class="bi bi-megaphone"></i> @lang('localizationkeys.EditHoliday')</p>
                    @include('session-messages')
                    <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                    <div class="row d-flex">
                        <form action="{{ route('holidays.update', $holiday) }}" method="POST">
                            @csrf
                            @method('PUT')
                            <input type="hidden" name="session_id" value="{{ $holiday->session_id }}">

                            <div class="row">
                                <div class="col-md-3 mb-3">
                                    <label for="holiday_date" class="form-label">@lang('localizationkeys.HolidayDate')</label>
                                    <input type="text" name="holiday_date" class="form-control" id="holiday_date" value="{{ old('holiday_date', \Carbon\Carbon::parse($holiday->holiday_date)->format('d/m/Y')) }}">
                                </div>
                                <div class="col-md-3 mb-3">
                                    <label for="name" class="form-label">@lang('localizationkeys.Name')</label>
                                    <input type="text" name="name" class="form-control" id="name"
                                        value="{{ old('name', $holiday->name) }}">
                            </div>
                            
                            @include('components.ckeditor.editor', [
                                'name' => 'note',
                                'value' => $holiday->note,
                                'label' => __('localizationkeys.Note')
                            ])

                             <input type="hidden" name="is_show_on_notice" value="0">
                            <div class="form-check mb-3">
                                <input type="checkbox" class="form-check-input" id="is_show_on_notice" name="is_show_on_notice" value="1"
                                    {{ $holiday->is_show_on_notice ? 'checked' : '' }}>
                                <label class="form-check-label" for="is_show_on_notice">@lang('localizationkeys.IsShowOnNotice')</label>
                            </div>

                            <div class="mt-2">
                                <button type="submit" class="btn btn-outline-primary me-2">
                                    <i class="bi bi-check2"></i> @lang('localizationkeys.Update')
                                </button>

                                <a href="{{ route('holidays.index') }}" class="btn btn-outline-danger px-3">
                                    <i class="fa-solid fa-xmark"></i> @lang('localizationkeys.Cancel')
                                </a>
                            </div>
                        </form>
                    </div>
                    </div>
                </div>
            </div>
            @include('layouts.footer')
        </div>
    </div>
</div>
<script>
document.addEventListener('DOMContentLoaded', function () {
    flatpickr("#holiday_date", {
            enableTime: false,
            dateFormat: "d/m/Y"
        });
});
</script>

@endsection
