@extends('layouts.app')

@section('content')
<div class="container-fluid">
    <div class="row justify-content-start">
        @include('layouts.left-menu')
        <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
            <div class="row pt-2 mx-auto">
                <div class="col ">
                    <p class="display-6 my-2 fw-bold" style="font-size: 20px"><i class="bi bi-megaphone"></i> @lang('localizationkeys.EditNotice')</p>
                    @include('session-messages')
                    <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                    <div class="row d-flex">
                        <form action="{{ route('notice.update', $notice) }}" method="POST">
                            @csrf
                            @method('PUT')
                            <input type="hidden" name="session_id" value="{{ $notice->session_id }}">

                            <div class="row">
                                {{-- From Date --}}
                                <div class="col-md-3 mb-3">
                                    <label for="from_date" class="form-label">@lang('localizationkeys.FromDate')</label>
                                    <input type="text" name="from_date" class="form-control" id="from_date"
                                        value="{{ old('from_date', \Carbon\Carbon::parse($notice->from_date)->format('d-m-Y h:i A')) }}">
                                </div>

                                {{-- To Date --}}
                                <div class="col-md-3 mb-3">
                                    <label for="to_date" class="form-label">@lang('localizationkeys.ToDate')</label>
                                    <input type="text" name="to_date" class="form-control" id="to_date"
                                        value="{{ old('to_date', \Carbon\Carbon::parse($notice->to_date)->format('d-m-Y h:i A')) }}">
                                </div>

                                {{-- Notice Type --}}
                                <div class="col-md-3 mb-3">
                                    <label for="notice_type" class="form-label">@lang('localizationkeys.NoticeType')</label>
                                    <select name="notice_type" class="form-select" id="notice_type" required>
                                        <option value="">@lang('localizationkeys.SelectNoticeType')</option>
                                        <option value="online" {{ old('notice_type', $notice->notice_type) == 'online' ? 'selected' : '' }}>@lang('localizationkeys.Online')</option>
                                        <option value="oncampus" {{ old('notice_type', $notice->notice_type) == 'oncampus' ? 'selected' : '' }}>@lang('localizationkeys.OnCampus')</option>
                                        <option value="other" {{ old('notice_type', $notice->notice_type) == 'other' ? 'selected' : '' }}>@lang('localizationkeys.Other')</option>
                                    </select>
                                </div>

                                {{-- Class ID --}}
                                <div class="col-md-3 mb-3">
                                    <label for="class_id" class="form-label">@lang('localizationkeys.Class')</label>
                                    <select name="class_id" id="class_id" class="form-select">
                                        <option value="">@lang('localizationkeys.SelectClass')(optional)</option>
                                        @foreach($school_classes as $class)
                                            <option value="{{ $class->id }}"
                                                {{ old('class_id', $notice->class_id) == $class->id ? 'selected' : '' }}>
                                                {{ $class->class_name }}
                                            </option>
                                        @endforeach
                                    </select>
                                </div>
                            </div>
                            <div class="col-md-6 mb-3">
                                <label for="notice_title" class="form-label">@lang('localizationkeys.NoticeTitle')</label>
                                <textarea type="text" name="notice_title" class="form-control" id="notice_title">{{ old('notice_title',$notice->notice_title) }}</textarea>
                            </div>
                            {{-- Notice Content --}}
                            @include('components.ckeditor.editor', [
                                'name' => 'notice',
                                'value' => $notice->notice
                            ])

                            <button type="submit" class="btn btn-outline-primary">
                                 @lang('localizationkeys.Update')
                            </button>
                            <a href="{{ route('notice.index') }}">
                            <button type="button"  class=" px-3 btn btn-outline-danger">
                            @lang('localizationkeys.Cancel')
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
        defaultDate: '{{ old("from_date", \Carbon\Carbon::parse($notice->from_date)->format("d-m-Y h:i A")) }}'
    });

    flatpickr("#to_date", {
        enableTime: true,
        dateFormat: "d-m-Y h:i K",
        time_24hr: false,
        defaultDate: '{{ old("to_date", \Carbon\Carbon::parse($notice->to_date)->format("d-m-Y h:i A")) }}'
    });
</script>
@endsection
