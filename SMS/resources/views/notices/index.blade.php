@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            {{-- Left Sidebar --}}
            @include('layouts.left-menu')

            {{-- Main Content --}}
            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-2">
                     @php
                        $role = Auth::user()->role;
                        $userRole = \App\Models\Role::where('name', $role)->first();
                    @endphp
                    <div class="col ">
                        <p class="display-6 my-3 fw-bold" style="font-size: 20px">
                            <i class="bi bi-megaphone pe-2"></i>@lang('localizationkeys.NoticeList')
                        </p>
                        

                        @include('session-messages')
                        @if(Auth::check() && ($role == 'Admin' || ($userRole && $userRole->is_system_admin)))
                        <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                            <div class="d-flex justify-content-end align-items-center mb-3">
                            <a href="{{ route('notice.create') }}" class="btn btn-outline-primary btn px-4">
                               @lang('localizationkeys.CreateNewNotice')
                            </a>
                        </div>
                        @endif
                            @if($notices)
                                <div class="table-responsive border rounded">
                                    <table class="table table-bordered">
                                        <thead class="table-light" style="position: sticky; top: 0; z-index: 1;">
                                            <tr>
                                                <th>#</th>
                                                <th>@lang('localizationkeys.NoticeTitle')</th>
                                                <th>@lang('localizationkeys.Notice')</th>
                                                <th>@lang('localizationkeys.FromDate')</th>
                                                <th>@lang('localizationkeys.ToDate')</th>
                                                <th>@lang('localizationkeys.Type')</th>
                                                <th>@lang('localizationkeys.Class')</th>
                                                @if(Auth::check() && ($role == 'Admin' || ($userRole && $userRole->is_system_admin)))
                                                <th>@lang('localizationkeys.Actions')</th>
                                                @endif
                                            </tr>
                                        </thead>
                                        <tbody class="bg-white-10">
                                            @foreach ($notices as $index => $notice)
                                                <tr>
                                                    <td>{{ $notices->firstItem() + $index }}</td>
                                                    <td>{{ $notice->notice_title }}</td>
                                                    <td>{{ strip_tags($notice->notice) }}</td>
                                                    <td>{{ $notice->from_date }}</td>
                                                    <td>{{ $notice->to_date }}</td>
                                                    <td>{{ ucfirst($notice->notice_type) }}</td>
                                                    <td>{{ $notice->schoolClass ? $notice->schoolClass->class_name : '-' }}</td>
                                                    @if(Auth::check() && ($role == 'Admin' || ($userRole && $userRole->is_system_admin)))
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
                                                    @endif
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