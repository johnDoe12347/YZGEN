@extends('layouts.app')

@section('content')
    <style>
        .line-input {
            border: none;
            border-bottom: 2px solid #000;
            width: 250px;
            outline: none;
            padding: 2px 4px;
            background: transparent;
            font-size: 14px;
        }

        .line-input::placeholder {
            color: transparent;
        }
    </style>
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-2 mx-auto">
                    <div class="col ">
                        <p class="display-6 my-2 fw-bold" style="font-size: 20px">
                            <i class="bi bi-megaphone"></i> @lang('localizationkeys.CreateHoliday')
                        </p>
                        @include('session-messages')
                        <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                            <div class="row d-flex">
                                <form action="{{route('holidays.store')}}" method="POST">
                                    @csrf
                                    <input type="hidden" name="session_id" value="{{$current_school_session_id}}">
                                    <div class=" d-flex align-items-center mb-4">
                                        <label for="name" class="form-label mb-0 me-2 fw-semibold">
                                            Name
                                        </label>
                                        <input type="text" name="name" id="name" class="line-input" value="{{ old('name') }}" required>
                                    </div>
                                    <div class="row">
                                        {{-- From Date --}}
                                        <div class="col-md-3 mb-3">
                                            <label for="from_date"
                                                class="form-label">@lang('localizationkeys.HolidayDate')</label>
                                            <input type="text"  placeholder="dd/mm/yyyy" name="holiday_date" class="form-control"
                                                id="holiday_date"  value="{{ old('holiday_date') }}"  required>
                                        </div>
                                    </div>
                                    @include('components.ckeditor.editor', ['name' => 'note', 'label' => __('localizationkeys.Note')])
                                    <div class="form-check mt-3 mb-4">
                                        <input type="hidden" name="is_show_on_notice" value="0">

                                       <input type="checkbox"  class="form-check-input" name="is_show_on_notice"  id="is_show_on_notice"  value="1"  {{ old('is_show_on_notice') ? 'checked' : '' }}>
                                        <label class="form-check-label" for="is_show_on_notice">@lang('localizationkeys.IsShowOnNotice')</label>
                                    </div>

                                    <button type="submit" class="btn btn-outline-primary">
                                        <i class="bi bi-check2"></i> @lang('localizationkeys.Save')
                                    </button>
                                    <a href="{{ route('holidays.index') }}">
                                        <button type="button" class=" px-3 btn btn-outline-danger">
                                            <i class="fa-solid fa-xmark"></i> @lang('localizationkeys.Cancel')
                                        </button>
                                    </a>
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
    
    flatpickr("#holiday_date", {
            enableTime: false,
            dateFormat: "d/m/Y",
            defaultDate: '{{ old("holiday_date") }}'
        });

    </script>
@endsection