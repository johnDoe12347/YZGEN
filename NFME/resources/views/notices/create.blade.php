@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-2">
                    <div class="col ps-4">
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
                                            <input type="datetime-local" name="from_date" class="form-control"
                                                id="from_date">
                                        </div>

                                        {{-- To Date --}}
                                        <div class="col-md-3 mb-3">
                                            <label for="to_date" class="form-label">@lang('localizationkeys.ToDate')</label>
                                            <input type="datetime-local" name="to_date" class="form-control" id="to_date">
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
                                                @foreach($classes as $class)
                                                    <option value="{{$class->id}}">{{$class->class_name}}</option>
                                                @endforeach
                                            </select>
                                        </div>
                                    </div>

                                    {{-- Notice Content --}}
                                    @include('components.ckeditor.editor', ['name' => 'notice'])

                                    <button type="submit" class="btn btn-outline-primary">
                                        <i class="bi bi-check2"></i> @lang('localizationkeys.Save')
                                    </button>
                                </form>
                            </div>
                        </div>
                    </div>
                </div>
                @include('layouts.footer')
            </div>
        </div>
    </div>
@endsection