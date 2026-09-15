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
                            <i class="bi bi-megaphone"></i> @lang('localizationkeys.CreateNotice')
                        </p>
                        @include('session-messages')
                        <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                            <div class="row d-flex">
                                <form action="{{route('notice.store')}}" method="POST">
                                    @csrf
                                    <input type="hidden" name="session_id" value="{{$current_school_session_id}}">
                                    <div class="row">
                                        {{-- From Date --}}
                                        <div class="col-md-3 mb-3">
                                            <label for="from_date"
                                                class="form-label">@lang('localizationkeys.FromDate')</label>
                                            <input type="text" placeholder="dd/mm/yyyy" name="from_date"
                                                class="form-control" id="from_date">
                                        </div>

                                        {{-- To Date --}}
                                        <div class="col-md-3 mb-3">
                                            <label for="to_date" class="form-label">@lang('localizationkeys.ToDate')</label>
                                            <input type="text" name="to_date" placeholder="dd/mm/yyyy" class="form-control"
                                                id="to_date">
                                        </div>

                                        {{-- Notice Type --}}
                                        <div class="col-md-3 mb-3">
                                            <label for="notice_type"
                                                class="form-label">@lang('localizationkeys.NoticeType')</label>
                                            <select name="notice_type" class="form-select" id="notice_type" required>
                                                <option value="">@lang('localizationkeys.SelectNoticeType')</option>
                                                <option value="online">@lang('localizationkeys.Online')</option>
                                                <option value="oncampus">@lang('localizationkeys.OnCampus')</option>
                                                <option value="other">@lang('localizationkeys.Other')</option>
                                            </select>
                                        </div>

                                        {{-- Class ID --}}
                                        <div class="col-md-3 mb-3">
                                            <label for="class_id" class="form-label">@lang('localizationkeys.Class')</label>
                                            <select name="class_id" id="class_id" class="form-select">
                                                <option value="">@lang('localizationkeys.AllClasses')</option>
                                                @foreach($school_classes as $class)
                                                    <option value="{{$class->id}}">{{$class->class_name}}</option>
                                                @endforeach
                                            </select>
                                        </div>
                                    </div>
                                    <div class="col-md-6 mb-3">
                                        <label for="notice_title"
                                            class="form-label">@lang('localizationkeys.NoticeTitle')</label>
                                        <textarea type="text" name="notice_title" id="notice_title"
                                            class="form-control"></textarea>
                                    </div>

                                    {{-- Notice Content --}}
                                    @include('components.ckeditor.editor', ['name' => 'notice'])

                                    <button type="submit" class="btn btn-outline-primary">
                                        <i class="bi bi-check2"></i> @lang('localizationkeys.Save')
                                    </button>
                                    <a href="{{ route('notice.index') }}">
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
        // Flatpickr
        flatpickr("#from_date", {
            enableTime: true,
            dateFormat: "d-m-Y h:i K",
            time_24hr: false,
            defaultDate: '{{ old("from_date") }}'
        });

        flatpickr("#to_date", {
            enableTime: true,
            dateFormat: "d-m-Y h:i K",
            time_24hr: false,
            defaultDate: '{{ old("to_date") }}'
        });
    </script>
@endsection