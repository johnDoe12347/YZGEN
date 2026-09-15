@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            {{-- Left Sidebar --}}
            @include('layouts.left-menu')

            {{-- Main Content --}}
            <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-2">
                    <div class="col ps-3">
                        <div class="d-flex justify-content-between align-items-center my-3">
                            <p class="display-6 my-2 fw-bold" style="font-size: 20px">
                                <i class="bi bi-megaphone pe-2"></i>@lang('localizationkeys.NoticeList')
                            </p>
                            <a href="{{ route('notice.create') }}" class="btn btn-outline-primary btn px-4">
                                <i class="fa-solid fa-plus"></i> @lang('localizationkeys.CreateNewNotice')
                            </a>
                        </div>

                        @include('session-messages')
                        <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                            @if($notices)
                                <div class="table-responsive border rounded">
                                    <table class="table table-bordered">
                                        <thead class="table-light" style="position: sticky; top: 0; z-index: 1;">
                                            <tr>
                                                <th>@lang('localizationkeys.Notice')</th>
                                                <th>@lang('localizationkeys.FromDate')</th>
                                                <th>@lang('localizationkeys.ToDate')</th>
                                                <th>@lang('localizationkeys.Type')</th>
                                                <th>@lang('localizationkeys.Class')</th>
                                                <th>@lang('localizationkeys.Actions')</th>
                                            </tr>
                                        </thead>
                                        <tbody class="bg-white-10">
                                            @foreach($notices as $notice)
                                                <tr>
                                                    <td>{{ strip_tags($notice->notice) }}</td>
                                                    <td>{{ $notice->from_date }}</td>
                                                    <td>{{ $notice->to_date }}</td>
                                                    <td>{{ ucfirst($notice->notice_type) }}</td>
                                                    <td>{{ $notice->schoolClass ? $notice->schoolClass->class_name : '-' }}</td>
                                                    <td>
                                                        <a href="{{ route('notice.edit', $notice->id) }}"
                                                            class="btn btn-outline-primary btn-sm">@lang('localizationkeys.Edit')</a>

                                                        <form action="{{ route('notice.destroy', $notice->id) }}" method="POST"
                                                            style="display:inline-block;"
                                                            onsubmit="return confirm('Are you sure you want to delete this notice?');">
                                                            @csrf
                                                            @method('DELETE')
                                                            <button type="submit"
                                                                class="btn btn-outline-danger btn-sm">@lang('localizationkeys.Delete')</button>
                                                        </form>
                                                    </td>
                                                </tr>
                                            @endforeach
                                        </tbody>
                                    </table>
                                    {{$notices->links()}}
                                </div>
                            @else
                                <p>@lang('localizationkeys.NoDataFound')</p>
                            @endif
                        </div>
                    </div>
                </div>

                @include('layouts.footer')
            </div>
        </div>
    </div>
@endsection